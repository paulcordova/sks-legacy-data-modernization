// ApplyStockAdjustment.cs
// Purpose: use case that applies a manual stock adjustment. Orchestrates; does not compute or validate.
// Layer: Logic.
// Rules: CONTRATO-011 (entity computes, service orders), CONTRATO-004 (explicit transaction).
// Concurrency: the stock is loaded and validated INSIDE the transaction to shrink the read-modify-write
// window. The target database must still provide row locking (UPDLOCK/ROWLOCK in SQL Server) or an
// optimistic check (rowversion) for real protection; SQLite serializes writers but does not lock reads.
// See P-19 in docs_pending.

using System;
using BusinessObjects;

namespace SKS.Logic
{
    public sealed class ApplyStockAdjustment
    {
        private readonly IStockStore _store;

        public ApplyStockAdjustment(IStockStore store)
        {
            _store = store ?? throw new ArgumentNullException(nameof(store));
        }

        public AdjustmentResult Execute(AdjustmentRequest request)
        {
            AdjustmentResult result = null;

            _store.InTransaction(() =>
            {
                var stock = _store.LoadStock(request.StockId);
                if (stock == null)
                {
                    result = new AdjustmentResult(false, 0m, 0m, 0, 0, "stock not found");
                    return;
                }

                if (!stock.IsValidAdjustment(request.NewPrice, request.NewQuantity))
                {
                    result = new AdjustmentResult(false, 0m, 0m, 0, 0, "invalid adjustment");
                    return;
                }

                if (!stock.HasChanges(request.NewPrice, request.NewQuantity))
                {
                    result = new AdjustmentResult(false, 0m, 0m, 0, 0, "no changes: skipped");
                    return;
                }

                decimal deltaPrice = stock.DeltaPrice(request.NewPrice);
                decimal deltaQuantity = stock.DeltaQuantity(request.NewQuantity);

                stock.ApplyAdjustment(request.NewPrice, request.NewQuantity);
                _store.SaveStock(stock);

                int movementId = _store.RegisterMovement(stock.StockID ?? 0, deltaQuantity, deltaPrice,
                                                         request.User, request.Date, "MOD");

                int logId = _store.RegisterLog(request.User, request.Date, deltaQuantity, deltaPrice,
                                               stock.ProductID, stock.StockID ?? 0, "MANUAL", movementId);

                _store.AdjustProductUnits(stock.ProductID, deltaQuantity);

                result = new AdjustmentResult(true, deltaPrice, deltaQuantity, movementId, logId, "applied");
            });

            return result;
        }
    }
}