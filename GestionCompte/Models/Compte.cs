using System.ComponentModel.DataAnnotations;
using Models.Enums;

namespace Models
{
    public class Compte
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le numéro de compte est obligatoire")]
        [StringLength(20, ErrorMessage = "Le numéro de compte ne peut pas dépasser 20 caractères")]
        public string NumeroCompte { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le nom du titulaire est obligatoire")]
        [StringLength(100, ErrorMessage = "Le nom du titulaire ne peut pas dépasser 100 caractères")]
        public string Titulaire { get; set; } = string.Empty;

        [Required]
        public TypeCompte Type { get; set; }

        [Required]
        public decimal Solde { get; set; }

        public DateTime DateCreation { get; set; } = DateTime.Now;

        [Required]
        public StatutCompte Statut { get; set; } = StatutCompte.Actif;

        public DateTime? DateDeblocage { get; set; }

        public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
    }
}