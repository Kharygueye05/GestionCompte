using Microsoft.AspNetCore.Mvc;
using Models.Enums;
using Services;

namespace Controllers
{
    public class CompteController : Controller
    {
        private readonly ICompteService _compteService;
        private readonly ILogger<CompteController> _logger;

        public CompteController(ICompteService compteService, ILogger<CompteController> logger)
        {
            _compteService = compteService;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Details(string numeroCompte, int page = 1, string? typeFilter = null)
        {
            try
            {
                if (string.IsNullOrEmpty(numeroCompte))
                {
                    return RedirectToAction("Index");
                }

                var compte = _compteService.GetCompteByNumero(numeroCompte);

                if (compte == null)
                {
                    ViewBag.ErrorMessage = "Compte introuvable";
                    return View("Index");
                }

                TypeTransaction? filter = null;
                if (!string.IsNullOrEmpty(typeFilter))
                {
                    if (Enum.TryParse<TypeTransaction>(typeFilter, out var parsedFilter))
                    {
                        filter = parsedFilter;
                    }
                }

                int pageSize = 5;
                var transactions = _compteService.GetTransactionsByCompte(compte.Id, page, pageSize, filter);
                var totalTransactions = _compteService.GetTotalTransactionsCount(compte.Id, filter);
                var totalPages = (int)Math.Ceiling(totalTransactions / (double)pageSize);



                var totalDepots = _compteService.GetTotalDepots(compte.Id);
                var totalRetraits = _compteService.GetTotalRetraits(compte.Id);
                var derniereTransaction = _compteService.GetDerniereTransactionDate(compte.Id);
                var nombreTransactions = _compteService.GetTotalTransactionsCount(compte.Id);



                ViewBag.Compte = compte;
                ViewBag.Transactions = transactions;
                ViewBag.CurrentPage = page;
                ViewBag.TotalPages = totalPages;
                ViewBag.TypeFilter = typeFilter;
                ViewBag.TotalDepots = totalDepots;
                ViewBag.TotalRetraits = totalRetraits;
                ViewBag.DerniereTransaction = derniereTransaction;
                ViewBag.NombreTransactions = nombreTransactions;

                return View();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la récupération des détails du compte ");
                ViewBag.ErrorMessage = "Erreur";
                return View("Index");
            }
        }

        [HttpPost]
        public IActionResult Search(string numeroCompte)
        {
            if (string.IsNullOrWhiteSpace(numeroCompte))
            {
                ViewBag.ErrorMessage = "Entrer un numéro de compte.";
                return View("Index");
            }

            return RedirectToAction("Details", new { numeroCompte = numeroCompte.Trim() });
        }
    }
}