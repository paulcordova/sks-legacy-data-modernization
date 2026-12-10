// ApplyStockAdjustmentIntegrationTests.cs
// Purpose: end-to-end test of the use case + EntitySpaces adapter against a real database (a temp copy).
// Layer: Tests (integration).
// Rules: CONTRATO-011 (service orchestrates), CONTRATO-004 (explicit transaction), REGLA-016 (behaviour).

using System;
using BusinessObjects;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using SKS.Logic.Stores;

namespace SKS.Logic.Tests
{
    [TestClass]
    [DoNotParallelize]
    public class ApplyStockAdjustmentIntegrationTests : TempSqliteTestBase
    {
        private static Stocks FirstStock()
        {
            var query = new StocksQuery();
            query.SelectAll();
            var collection = new StocksCollection();
            collection.Load(query);
            Assert.IsTrue(collection.Count > 0, "Stocks table is empty");
            return collection[0];
        }

        [TestMethod]
        public void AppliesAdjustment_AndWritesMovementLogAndProduct()
        {
            var stock = FirstStock();
            var stockId = stock.StockID.Value;
            var productId = stock.ProductID;
            var originalPrice = stock.CurrentPrice;
            var originalQuantity = stock.CurrentQuantity;

            var product = new Products();
            Assert.IsTrue(product.LoadByPrimaryKey(productId));
            int unitsBefore = product.UnitsInStock ?? 0;

            var store = new EsStockStore();
            var service = new ApplyStockAdjustment(store);

            var result = service.Execute(new AdjustmentRequest(
                stockId,
                originalPrice + 1m,
                originalQuantity - 1m,
                "integration-test",
                new DateTime(2026, 12, 10)));

            Assert.IsTrue(result.Applied, result.Reason);
            Assert.AreEqual(1m, result.DeltaPrice);
            Assert.AreEqual(-1m, result.DeltaQuantity);

            var reloadedStock = new Stocks();
            Assert.IsTrue(reloadedStock.LoadByPrimaryKey(stockId));
            Assert.AreEqual(originalPrice + 1m, reloadedStock.CurrentPrice);
            Assert.AreEqual(originalQuantity - 1m, reloadedStock.CurrentQuantity);

            var movement = new ManualStocks();
            Assert.IsTrue(movement.LoadByPrimaryKey(result.MovementId));
            Assert.AreEqual("MOD", movement.Action);

            var log = new StockLog();
            Assert.IsTrue(log.LoadByPrimaryKey(result.LogId));
            Assert.AreEqual("MANUAL", log.DocType);
            Assert.AreEqual<int?>(result.MovementId, log.DocID);

            var reloadedProduct = new Products();
            Assert.IsTrue(reloadedProduct.LoadByPrimaryKey(productId));
            Assert.AreEqual<int?>(unitsBefore - 1, reloadedProduct.UnitsInStock);
        }

        [TestMethod]
        public void NoChanges_DoesNotWrite()
        {
            var stock = FirstStock();

            var service = new ApplyStockAdjustment(new EsStockStore());
            var result = service.Execute(new AdjustmentRequest(
                stock.StockID.Value,
                stock.CurrentPrice,
                stock.CurrentQuantity,
                "integration-test",
                new DateTime(2026, 12, 10)));

            Assert.IsFalse(result.Applied);
            StringAssert.Contains(result.Reason, "no changes");
            Assert.AreEqual(0, result.MovementId);
            Assert.AreEqual(0, result.LogId);
        }

        [TestMethod]
        public void InvalidAdjustment_IsRejectedWithoutWriting()
        {
            var stock = FirstStock();

            var service = new ApplyStockAdjustment(new EsStockStore());
            var result = service.Execute(new AdjustmentRequest(
                stock.StockID.Value,
                -1m,
                stock.CurrentQuantity,
                "integration-test",
                new DateTime(2026, 12, 10)));

            Assert.IsFalse(result.Applied);
            StringAssert.Contains(result.Reason, "invalid");
            Assert.AreEqual(0, result.MovementId);
        }
    }
}