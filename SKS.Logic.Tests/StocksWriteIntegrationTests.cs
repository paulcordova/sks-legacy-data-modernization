// StocksWriteIntegrationTests.cs
// Purpose: write path of the entity against the real database, inside the ambient scope.
// Layer: Tests (integration, writes rolled back by the base class).
// Rules: REGLA-016 (entity rules), CONTRATO-011.

using BusinessObjects;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace SKS.Logic.Tests
{
    [TestClass]
    public class StocksWriteIntegrationTests : SqliteTestBaseScoped
    {
        [TestMethod]
        public void ApplyAdjustment_PersistsInsideScope()
        {
            var query = new StocksQuery();
            query.SelectAll();

            var stocks = new StocksCollection();
            stocks.Load(query);
            Assert.IsTrue(stocks.Count > 0);

            var stock = stocks[0];
            var stockId = stock.StockID.Value;
            var originalPrice = stock.CurrentPrice;

            stock.ApplyAdjustment(originalPrice + 1m, stock.CurrentQuantity);
            stock.Save();

            var reloaded = new Stocks();
            Assert.IsTrue(reloaded.LoadByPrimaryKey(stockId));
            Assert.AreEqual(originalPrice + 1m, reloaded.CurrentPrice);
            // The base class rolls this write back on cleanup.
        }

        [TestMethod]
        public void AdjustProductUnits_PersistsInsideScope()
        {
            var query = new ProductsQuery();
            query.SelectAll();

            var products = new ProductsCollection();
            products.Load(query);
            Assert.IsTrue(products.Count > 0);

            var product = products[0];
            var productId = product.ProductID;
            int units = product.UnitsInStock ?? 0;

            product.UnitsInStock = units + 2;
            product.Save();

            var reloaded = new Products();
            Assert.IsTrue(reloaded.LoadByPrimaryKey(productId));
            Assert.AreEqual<int?>(units + 2, reloaded.UnitsInStock);
        }
    }
}