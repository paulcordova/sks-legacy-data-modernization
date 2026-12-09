// StocksRollbackTests.cs
// Purpose: proves that disposing an esTransactionScope without Complete() rolls the insert back.
// Layer: Tests (integration, explicit transaction).
// Notes: inherits the plain base on purpose; the test opens its own scope.

using BusinessObjects;
using EntitySpaces.Interfaces;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace SKS.Logic.Tests
{
    [TestClass]
    public class StocksRollbackTests : SqliteTestBase
    {
        [TestMethod]
        public void InsertInsideScope_IsRolledBackOnDispose()
        {
            int movementId;

            using (var scope = new esTransactionScope())
            {
                var movement = new ManualStocks
                {
                    StockID = 1,
                    Quantity = 1f,
                    Price = 0f,
                    User = "test",
                    Date = "2026-12-08",
                    Action = "TST"
                };

                movement.Save();
                movementId = movement.ManualID ?? 0;

                Assert.IsTrue(movementId > 0, "Identity was not returned");
                Assert.IsTrue(new ManualStocks().LoadByPrimaryKey(movementId), "Row is not visible inside the scope");
                // No scope.Complete(): the insert is rolled back on dispose.
            }

            Assert.IsFalse(new ManualStocks().LoadByPrimaryKey(movementId), "Row survived the rollback");
        }
    }
}