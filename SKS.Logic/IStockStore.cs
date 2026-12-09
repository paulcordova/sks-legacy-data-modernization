// IStockStore.cs
// Purpose: data boundary for the stock use case. Knows how to load and persist, not what the rules are.
// Layer: Logic (port). Implementations live outside this project (see Stores/EsStockStore.cs).
// Rules: CONTRATO-011 (service only orchestrates), CONTRATO-004 (transaction is explicit).

using System;
using BusinessObjects;

namespace SKS.Logic
{
    public interface IStockStore
    {
        Stocks LoadStock(int stockId);
        void SaveStock(Stocks stock);
        int RegisterMovement(int stockId, decimal deltaQuantity, decimal deltaPrice, string user, DateTime date, string action);
        int RegisterLog(string user, DateTime date, decimal deltaQuantity, decimal deltaPrice,
                        string productId, int stockId, string docType, int docId);
        void AdjustProductUnits(string productId, decimal deltaQuantity);

        // All or nothing. The store owns the transaction boundary, not the use case.
        void InTransaction(Action body);
    }
}