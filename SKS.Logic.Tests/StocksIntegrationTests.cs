// StocksIntegrationTests.cs
// Purpose: read-only checks that the generated layer reaches Orders.db through EntitySpaces.
// Layer: Tests (integration, no writes).
// Notes: no ambient scope needed; these tests never modify data.

using BusinessObjects;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace SKS.Logic.Tests
{
    [TestClass]
    public class StocksIntegrationTests : SqliteTestBase
    {
        [TestMethod]
        public void CanLoadStocksFromDatabase()
        {
            var query = new StocksQuery();
            query.SelectAll();

            var stocks = new StocksCollection();
            var loaded = stocks.Load(query);

            Assert.IsTrue(loaded, "The query returned no data");
            Assert.IsTrue(stocks.Count > 0, "Stocks table is empty");
        }

        [TestMethod]
        public void LoadedStock_ExposesDecimalValues()
        {
            var query = new StocksQuery();
            query.SelectAll();

            var stocks = new StocksCollection();
            stocks.Load(query);

            Assert.IsTrue(stocks.Count > 0);

            var stock = stocks[0];
            Assert.AreEqual((decimal)stock.Stock.GetValueOrDefault(), stock.CurrentQuantity);
        }
    }
}