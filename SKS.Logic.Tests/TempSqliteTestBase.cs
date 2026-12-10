// TempSqliteTestBase.cs
// Purpose: runs write tests against a throwaway copy of Orders.db, so the original file is never modified.
// Layer: Tests (base class).
// Notes: no ambient scope. The use case under test commits to the copy; the copy is deleted after each test.
// DoNotParallelize: esConfigSettings is process-wide, so classes must not run at the same time.

using System;
using System.IO;
using EntitySpaces.Interfaces;
using EntitySpaces.Loader;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace SKS.Logic.Tests
{
    [TestClass]
    [DoNotParallelize]
    public abstract class TempSqliteTestBase : SqliteTestBase
    {
        private const string ConnectionName = "SqliteTemp";
        private string _tempDbPath;

        [TestInitialize]
        public void TempSetUp()
        {
            esProviderFactory.Factory = new esDataProviderFactory();

            _tempDbPath = Path.Combine(Path.GetTempPath(), "sks-p05-" + Guid.NewGuid().ToString("N") + ".db");
            File.Copy(Path.Combine(AppContext.BaseDirectory, "Orders.db"), _tempDbPath, overwrite: true);

            var connectionString = "Data Source=" + _tempDbPath + ";Version=3;";
            var existing = esConfigSettings.ConnectionInfo.Connections[ConnectionName];

            if (existing != null)
                existing.ConnectionString = connectionString;
            else
                esConfigSettings.ConnectionInfo.Connections.Add(new esConnectionElement
                {
                    Name = ConnectionName,
                    Provider = "EntitySpaces.SqliteClientProvider",
                    ConnectionString = connectionString
                });

            esConfigSettings.ConnectionInfo.Default = ConnectionName;
        }

        [TestCleanup]
        public void TempTearDown()
        {
            // Release the file before deleting it.
            try { System.Data.SQLite.SQLiteConnection.ClearAllPools(); } catch { }
            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();
            try { System.Data.SQLite.SQLiteConnection.ClearAllPools(); } catch { }

            if (_tempDbPath != null && File.Exists(_tempDbPath))
                File.Delete(_tempDbPath);

            // Leave the shared configuration pointing at the normal test database.
            esConfigSettings.ConnectionInfo.Default = "SqliteTest";
        }
    }
}