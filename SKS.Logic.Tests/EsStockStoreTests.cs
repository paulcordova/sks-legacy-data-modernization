// EsStockStoreTests.cs
// Purpose: integration tests of the EntitySpaces adapter against Orders.db.
// Layer: Tests (integration, rolled back by SqliteTestBaseScoped).
// Rules: CONTRATO-011 (the adapter holds no rules).

using System;
using BusinessObjects;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using SKS.Logic.Stores;

namespace SKS.Logic.Tests
{
    [TestClass]
    public class EsStockStoreTests : SqliteTestBaseScoped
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
        public void LoadStock_ReturnsEntity()
        {
            var stock = FirstStock();
            var loaded = new EsStockStore().LoadStock(stock.StockID.Value);

            Assert.IsNotNull(loaded);
            Assert.AreEqual(stock.ProductID, loaded.ProductID);
        }

        [TestMethod]
        public void RegisterMovement_InsertsAndReturnsId()
        {
            var stock = FirstStock();
            var id = new EsStockStore().RegisterMovement(
                stock.StockID.Value, -1m, 0.5m, "test", new DateTime(2026, 12, 8), "MOD");

            Assert.IsTrue(id > 0);
            var reloaded = new ManualStocks();
            Assert.IsTrue(reloaded.LoadByPrimaryKey(id));
            Assert.AreEqual("MOD", reloaded.Action);
        }

        [TestMethod]
        public void RegisterLog_InsertsAndReturnsId()
        {
            var stock = FirstStock();
            var store = new EsStockStore();
            var movementId = store.RegisterMovement(
                stock.StockID.Value, -1m, 0m, "test", new DateTime(2026, 12, 8), "MOD");

            var id = store.RegisterLog(
                "test", new DateTime(2026, 12, 8), -1m, 0m,
                stock.ProductID, stock.StockID.Value, "MANUAL", movementId);

            Assert.IsTrue(id > 0);
            var reloaded = new StockLog();
            Assert.IsTrue(reloaded.LoadByPrimaryKey(id));
            Assert.AreEqual("MANUAL", reloaded.DocType);
            Assert.AreEqual<int?>(movementId, reloaded.DocID);
        }

        [TestMethod]
        public void AdjustProductUnits_UpdatesInsideScope()
        {
            var query = new ProductsQuery();
            query.SelectAll();
            var collection = new ProductsCollection();
            collection.Load(query);
            Assert.IsTrue(collection.Count > 0);

            var product = collection[0];
            int before = product.UnitsInStock ?? 0;

            new EsStockStore().AdjustProductUnits(product.ProductID, 2m);

            var reloaded = new Products();
            Assert.IsTrue(reloaded.LoadByPrimaryKey(product.ProductID));
            Assert.AreEqual<int?>(before + 2, reloaded.UnitsInStock);
        }
    }
}