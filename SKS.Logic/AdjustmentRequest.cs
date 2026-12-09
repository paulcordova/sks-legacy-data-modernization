// AdjustmentRequest.cs
// Purpose: input and output contracts of the stock adjustment use case.
// Layer: Logic.
// Rules: CONTRATO-005 (no UI types), CONTRATO-013 (English signatures).

using System;

namespace SKS.Logic
{
    public sealed record AdjustmentRequest(
        int StockId,
        decimal NewPrice,
        decimal NewQuantity,
        string User,
        DateTime Date);

    public sealed record AdjustmentResult(
        bool Applied,
        decimal DeltaPrice,
        decimal DeltaQuantity,
        int MovementId,
        int LogId,
        string Reason);
}