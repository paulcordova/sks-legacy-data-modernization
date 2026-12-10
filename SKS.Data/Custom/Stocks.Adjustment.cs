// Stocks.Adjustment.cs
// Purpose: stock entity rules (calculation and invariants). Lives next to the generated stub, never inside it.
// Layer: Data (custom partial of the generated entity).
// Rules: REGLA-017 (English identifiers), CONTRATO-011 (the entity computes).

using System;

namespace BusinessObjects
{
    // SQLite maps REAL to Single: values are rounded to 4 decimals when converted to decimal,
    // replicating the Currency type of the original VB6 application.
    public partial class Stocks
    {
        private static decimal ToDecimal(float? value)
            => value.HasValue ? Math.Round((decimal)value.Value, 4) : 0m;

        public decimal CurrentQuantity => ToDecimal(this.Stock);
        public decimal CurrentPrice => ToDecimal(this.StockPrice);

        public decimal DeltaQuantity(decimal newQuantity) => Math.Round(newQuantity - CurrentQuantity, 4);
        public decimal DeltaPrice(decimal newPrice) => Math.Round(newPrice - CurrentPrice, 4);

        public bool IsValidAdjustment(decimal newPrice, decimal newQuantity)
            => newPrice >= 0m && newQuantity >= 0m;

        public bool HasChanges(decimal newPrice, decimal newQuantity)
            => DeltaPrice(newPrice) != 0m || DeltaQuantity(newQuantity) != 0m;

        public void ApplyAdjustment(decimal newPrice, decimal newQuantity)
        {
            this.StockPrice = (float)Math.Round(newPrice, 4);
            this.Stock = (float)Math.Round(newQuantity, 4);
        }
    }
}