// SqliteTestBase.cs
// Purpose: registers the EntitySpaces provider factory and the SQLite connection once per test session.
// Layer: Tests (base class). Pattern taken from EntitySpaces.Northwind.Validation.
// Notes: if Orders.db is missing, the suite is skipped with an explicit message (see data/README.md).

using System;
using System.IO;
using EntitySpaces.Interfaces;
using EntitySpaces.Loader;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace SKS.Logic.Tests
{
    [TestClass]
    public abstract class SqliteTestBase
    {
        [TestInitialize]
        public void BaseInitialize()
        {
            ConfigureEntitySpaces();
        }

        private static void ConfigureEntitySpaces()
        {
            esProviderFactory.Factory = new esDataProviderFactory();

            if (esConfigSettings.ConnectionInfo.Connections["SqliteTest"] == null)
            {
                var dbPath = Path.Combine(AppContext.BaseDirectory, "Orders.db");
                if (!File.Exists(dbPath))
                    Assert.Inconclusive("Orders.db not found in the output folder. Run scripts/prepare-data.ps1 and rebuild.");

                var conn = new esConnectionElement
                {
                    Name = "SqliteTest",
                    Provider = "EntitySpaces.SqliteClientProvider",
                    ConnectionString = "Data Source=" + dbPath + ";Version=3;"
                };

                esConfigSettings.ConnectionInfo.Connections.Add(conn);
            }

            esConfigSettings.ConnectionInfo.Default = "SqliteTest";
        }
    }
}