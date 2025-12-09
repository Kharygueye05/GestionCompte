using Data;
using Microsoft.EntityFrameworkCore;
using Models;
using Models.Enums;

namespace Services.Impl
{
    public class CompteService : ICompteService
    {
        private readonly GesCompteDbContext _context;
        private readonly ILogger<CompteService> _logger;

        public CompteService(GesCompteDbContext context, ILogger<CompteService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public Compte? GetCompteByNumero(string numeroCompte)
        {
            try
            {
                return _context.Comptes
                    .Include(c => c.Transactions)
                    .FirstOrDefault(c => c.NumeroCompte == numeroCompte);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la récupération du compte ");
                throw;
            }
        }

        public IEnumerable<Transaction> GetTransactionsByCompte(int compteId, int pageNumber, int pageSize, TypeTransaction? typeFilter = null)
        {
            try
            {
                var query = _context.Transactions
                    .Where(t => t.CompteId == compteId);

                if (typeFilter.HasValue)
                {
                    query = query.Where(t => t.Type == typeFilter.Value);
                }

                return query
                    .OrderByDescending(t => t.Date)
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la récupération des transactions ");
                throw;
            }
        }

        public int GetTotalTransactionsCount(int compteId, TypeTransaction? typeFilter = null)
        {
            try
            {
                var query = _context.Transactions.Where(t => t.CompteId == compteId);

                if (typeFilter.HasValue)
                {
                    query = query.Where(t => t.Type == typeFilter.Value);
                }

                return query.Count();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur ");
                throw;
            }
        }

        public decimal GetTotalDepots(int compteId)
        {
            try
            {
                return _context.Transactions
                    .Where(t => t.CompteId == compteId && t.Type == TypeTransaction.Depot)
                    .Sum(t => t.Montant);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur", compteId);
                throw;
            }
        }

        public decimal GetTotalRetraits(int compteId)
        {
            try
            {
                return _context.Transactions
                    .Where(t => t.CompteId == compteId && t.Type == TypeTransaction.Retrait)
                    .Sum(t => t.Montant);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur");
                throw;
            }
        }

        public DateTime? GetDerniereTransactionDate(int compteId)
        {
            try
            {
                return _context.Transactions
                    .Where(t => t.CompteId == compteId)
                    .OrderByDescending(t => t.Date)
                    .Select(t => t.Date)
                    .FirstOrDefault();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la récupération de la dernière transaction  ");
                throw;
            }
        }
    }
}