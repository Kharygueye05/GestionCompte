using System.ComponentModel.DataAnnotations;
using Models.Enums;

namespace Models
{
    public class Transaction
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Identifiant obligatoire")]
        [StringLength(20, ErrorMessage = "L'identifiant ne peut pas dépasser 20 caractères")]
        public string IdTransaction { get; set; } = string.Empty;

        [Required]
        public DateTime Date { get; set; } = DateTime.Now;

        [Required]
        public TypeTransaction Type { get; set; }

        [Required]
        public decimal Montant { get; set; }

        [Required]
        public decimal SoldeApres { get; set; }

        [Required(ErrorMessage = " description obligatoire")]
        [StringLength(200, ErrorMessage = "La description ne peut pas dépasser 200 caractères")]
        public string Description { get; set; } = string.Empty;

       
        [Required]
        public int CompteId { get; set; }

        public Compte Compte { get; set; } = null!;
    }
}