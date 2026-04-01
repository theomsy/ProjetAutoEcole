using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ProjetAutoEcole.Mvc.Models
{
    public class Eleve
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Nom { get; set; }

        [Required]
        [StringLength(100)]
        public string Prenom { get; set; }

        [EmailAddress]
        public string Email { get; set; }

        [StringLength(20)]
        public string Telephone { get; set; }

        public ICollection<Lecon> Lecons { get; set; } = new List<Lecon>();

        public ICollection<Facturation> Facturations { get; set; } = new List<Facturation>();
    }
}