using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProjetAutoEcole.Mvc.Models
{
    public class Voiture
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(20)]
        public string Immatriculation { get; set; }

        [ForeignKey("ModeleVoiture")]
        public int ModeleVoitureId { get; set; }

        public ModeleVoiture ModeleVoiture { get; set; }

        public ICollection<Lecon> Lecons { get; set; } = new List<Lecon>();
    }
}