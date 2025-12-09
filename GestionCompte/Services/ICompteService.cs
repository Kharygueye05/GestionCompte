using Models;
using Models.Enums;

namespace Services
{
    public interface ICompteService
    {
        Compte? GetCompteByNumero(string numeroCompte);
        IEnumerable<Transaction> GetTransactionsByCompte(int compteId, int pageNumber, int pageSize, TypeTransaction? typeFilter = null);
        int GetTotalTransactionsCount(int compteId, TypeTransaction? typeFilter = null);
        decimal GetTotalDepots(int compteId);
        decimal GetTotalRetraits(int compteId);
        DateTime? GetDerniereTransactionDate(int compteId);
    }
}