// ApplyStockAdjustmentTests.cs
// Purpose: unit tests of the use case with an in-memory fake store. No database involved.
// Layer: Tests (unit).
// Rules: CONTRATO-011 (the service does not compute), CONTRATO-004 (transaction is delegated).

using System;
using System.Collections.Generic;
using BusinessObjects;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using SKS.Logic;

namespace SKS.Logic.Tests
{
    [TestClass]
    public class ApplyStockAdjustmentTests
    {

        #region "Fake store for testing"
        private sealed class FakeStockStore : IStockStore
        {
            public Stocks Stock;
            public readonly List<string> Calls = new List<string>();
            public bool FailOnLog;
            public bool RolledBack;
            public string UpdatedProduct;
            public decimal ProductDelta;
            public string MovementAction;
            public string LogDocType;
            public int LogDocId;
            public int MovementId;

            private int _nextId = 100;

            public bool InTransactionActive;
            public bool LoadedInsideTransaction;

            public Stocks LoadStock(int stockId)
            {
                LoadedInsideTransaction = InTransactionActive;
                return Stock;
            }

            public void SaveStock(Stocks stock) => Calls.Add("save " + stock.StockID);

            public int RegisterMovement(int stockId, decimal deltaQuantity, decimal deltaPrice,
                                        string user, DateTime date, string action)
            {
                MovementId = ++_nextId;
                MovementAction = action;
                Calls.Add("movement " + MovementId);
                return MovementId;
            }

            public int RegisterLog(string user, DateTime date, decimal deltaQuantity, decimal deltaPrice,
                                   string productId, int stockId, string docType, int docId)
            {
                if (FailOnLog) throw new InvalidOperationException("simulated StockLog failure");
                LogDocType = docType;
                LogDocId = docId;
                Calls.Add("log " + docId);
                return ++_nextId;
            }

            public void AdjustProductUnits(string productId, decimal deltaQuantity)
            {
                UpdatedProduct = productId;
                ProductDelta = deltaQuantity;
                Calls.Add("product " + productId);
            }

            public void InTransaction(Action body)
            {
                InTransactionActive = true;
                try { body(); }
                catch { Calls.Clear(); RolledBack = true; throw; }
                finally { InTransactionActive = false; }
            }
        }
        #endregion

        private static Stocks NewStock(float price = 5f, float quantity = 10f)
        {
            return new Stocks
            {
                StockID = 1,
                ProductID = "P-001",
                StockPrice = price,
                Stock = quantity
            };
        }

        private static readonly DateTime Date = new DateTime(2026, 12, 8);

        [TestMethod]
        public void NoChanges_DoesNotWrite()
        {
            var store = new FakeStockStore { Stock = NewStock() };
            var result = new ApplyStockAdjustment(store).Execute(new AdjustmentRequest(1, 5m, 10m, "acantillo", Date));

            Assert.IsFalse(result.Applied);
            Assert.AreEqual(0, store.Calls.Count);
            StringAssert.Contains(result.Reason, "no changes");
        }

        [TestMethod]
        public void PriceOnly_AppliesAndRegisters()
        {
            var store = new FakeStockStore { Stock = NewStock() };
            var result = new ApplyStockAdjustment(store).Execute(new AdjustmentRequest(1, 5.5m, 10m, "acantillo", Date));

            Assert.IsTrue(result.Applied);
            Assert.AreEqual(0.5m, result.DeltaPrice);
            Assert.AreEqual(0m, result.DeltaQuantity);
            Assert.AreEqual(4, store.Calls.Count);
            Assert.AreEqual("MOD", store.MovementAction);
            Assert.AreEqual("MANUAL", store.LogDocType);
            Assert.AreEqual(store.MovementId, store.LogDocId);
        }

        [TestMethod]
        public void QuantityOnly_UpdatesProductWithItsId()
        {
            var store = new FakeStockStore { Stock = NewStock() };
            var result = new ApplyStockAdjustment(store).Execute(new AdjustmentRequest(1, 5m, 8m, "acantillo", Date));

            Assert.IsTrue(result.Applied);
            Assert.AreEqual(-2m, result.DeltaQuantity);
            Assert.AreEqual("P-001", store.UpdatedProduct);
            Assert.AreEqual(-2m, store.ProductDelta);
        }

        [TestMethod]
        public void InvalidAdjustment_IsRejectedWithoutWriting()
        {
            var store = new FakeStockStore { Stock = NewStock() };
            var result = new ApplyStockAdjustment(store).Execute(new AdjustmentRequest(1, -1m, 10m, "acantillo", Date));

            Assert.IsFalse(result.Applied);
            Assert.AreEqual(0, store.Calls.Count);
            StringAssert.Contains(result.Reason, "invalid");
        }

        [TestMethod]
        public void LogFailure_RollsBackEverything()
        {
            var store = new FakeStockStore { Stock = NewStock(), FailOnLog = true };

            Assert.ThrowsExactly<InvalidOperationException>(() =>
                new ApplyStockAdjustment(store).Execute(new AdjustmentRequest(1, 5.5m, 10m, "acantillo", Date)));

            Assert.IsTrue(store.RolledBack);
            Assert.AreEqual(0, store.Calls.Count);
        }

        [TestMethod]
        public void PriceFromFloat_ConvertsWithoutGarbage()
        {
            // 5.1f is not exactly 5.1 in binary: the entity rounds to 4 decimals.
            var stock = NewStock(price: 5.1f);
            Assert.AreEqual(5.1m, stock.CurrentPrice);
            Assert.AreEqual(0.1m, stock.DeltaPrice(5.2m));
        }

        [TestMethod]
        public void QuantityFromFloat_ConvertsWithoutGarbage()
        {
            var stock = NewStock(quantity: 0.1f);
            Assert.AreEqual(0.1m, stock.CurrentQuantity);
            Assert.AreEqual(-0.1m, stock.DeltaQuantity(0m));
        }

        [TestMethod]
        public void LoadsStockInsideTransaction()
        {
            var store = new FakeStockStore { Stock = NewStock() };
            new ApplyStockAdjustment(store).Execute(new AdjustmentRequest(1, 5.5m, 10m, "acantillo", Date));

            Assert.IsTrue(store.LoadedInsideTransaction,
                "LoadStock must run inside the transaction to shrink the read-modify-write window");
        }

        [TestMethod]
        public void MissingStock_IsRejected()
        {
            var store = new FakeStockStore { Stock = null };
            var result = new ApplyStockAdjustment(store).Execute(new AdjustmentRequest(99, 5m, 10m, "acantillo", Date));

            Assert.IsFalse(result.Applied);
            StringAssert.Contains(result.Reason, "not found");
        }
    }
}