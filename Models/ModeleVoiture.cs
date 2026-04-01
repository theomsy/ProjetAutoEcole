using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ProjetAutoEcole.Mvc.Models
{
    public class ModeleVoiture
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Libelle { get; set; }

        public ICollection<Voiture> Voitures { get; set; } = new List<Voiture>();
    }
}