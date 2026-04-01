using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ProjetAutoEcole.Mvc.Models
{
    public class Moniteur
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Nom { get; set; }

        [Required]
        [StringLength(100)]
        public string Prenom { get; set; }

        public ICollection<Lecon> Lecons { get; set; } = new List<Lecon>();
    }
}