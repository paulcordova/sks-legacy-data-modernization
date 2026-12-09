// EsStockStore.cs
// Purpose: EntitySpaces implementation of IStockStore. Translates the use case calls into generated entities.
// Layer: Infrastructure (kept inside Logic for the pilot; in production it moves to its own assembly, P-04).
// Rules: CONTRATO-011 (no business logic here), explicit transaction with esTransactionScope.Complete().

using System;
using System.Globalization;
using BusinessObjects;
using EntitySpaces.Interfaces;

namespace SKS.Logic.Stores
{
    public sealed class EsStockStore : IStockStore
    {
        private static string ToSqliteDate(DateTime value)
            => value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

        public Stocks LoadStock(int stockId)
        {
            var stock = new Stocks();
            return stock.LoadByPrimaryKey(stockId) ? stock : null;
        }

        public void SaveStock(Stocks stock)
        {
            stock.Save();
        }

        public int RegisterMovement(int stockId, decimal deltaQuantity, decimal deltaPrice,
                                    string user, DateTime date, string action)
        {
            var movement = new ManualStocks
            {
                StockID = stockId,
                Quantity = (float)deltaQuantity,
                Price = (float)deltaPrice,
                User = user,
                Date = ToSqliteDate(date),
                Action = action
            };

            movement.Save();
            return movement.ManualID ?? 0;
        }

        public int RegisterLog(string user, DateTime date, decimal deltaQuantity, decimal deltaPrice,
                               string productId, int stockId, string docType, int docId)
        {
            var log = new StockLog
            {
                User = user,
                Date = ToSqliteDate(date),
                Quantity = (float)deltaQuantity,
                StockPrice = (float)deltaPrice,
                ProductID = productId,
                StockID = stockId,
                DocType = docType,
                DocID = docId
            };

            log.Save();
            return log.Id ?? 0;
        }

        public void AdjustProductUnits(string productId, decimal deltaQuantity)
        {
            var product = new Products();
            if (!product.LoadByPrimaryKey(productId))
                throw new InvalidOperationException("Product not found: " + productId);

            // UnitsInStock is Int32?: the delta is truncated to an integer.
            product.UnitsInStock = (product.UnitsInStock ?? 0) + (int)deltaQuantity;
            product.Save();
        }

        public void InTransaction(Action body)
        {
            using (var scope = new esTransactionScope())
            {
                body();
                scope.Complete();
            }
        }
    }
}