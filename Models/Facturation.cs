using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProjetAutoEcole.Mvc.Models
{
    public class Facturation
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public decimal Montant { get; set; }

        [Required]
        [StringLength(50)]
        public string ModeFacturation { get; set; }

        [Required]
        public DateTime DateFacture { get; set; }

        [ForeignKey("Eleve")]
        public int EleveId { get; set; }
        public Eleve Eleve { get; set; }
    }
}