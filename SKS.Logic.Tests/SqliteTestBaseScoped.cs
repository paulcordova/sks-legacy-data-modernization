// SqliteTestBaseScoped.cs
// Purpose: base for tests that write. Opens an ambient esTransactionScope per test and rolls it back.
// Layer: Tests (base class).
// Notes: Dispose without Complete() rolls back. ClearAllPools + GC avoid "database is locked" between tests.

using System;
using EntitySpaces.Interfaces;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace SKS.Logic.Tests
{
    [TestClass]
    public abstract class SqliteTestBaseScoped : SqliteTestBase
    {
        private IDisposable _scope;

        [TestInitialize]
        public void ScopedInitialize()
        {
            _scope = new esTransactionScope();
        }

        [TestCleanup]
        public void ScopedCleanup()
        {
            // Dispose without Complete() => rollback of the ambient transaction.
            _scope?.Dispose();
            _scope = null;

            // SQLite keeps the file lock while pooled connections are open. A constraint failure inside
            // the scope can leave one connection unreleased, so the next test fails with "database is locked".
            try { System.Data.SQLite.SQLiteConnection.ClearAllPools(); } catch { }

            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();

            try { System.Data.SQLite.SQLiteConnection.ClearAllPools(); } catch { }
        }
    }
}