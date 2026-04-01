using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProjetAutoEcole.Mvc.Models
{
    public class Lecon
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public DateTime DateHeureDebut { get; set; }

        [Required]
        public int DureeMinutes { get; set; }

        [ForeignKey("Eleve")]
        public int EleveId { get; set; }
        public Eleve Eleve { get; set; }

        [ForeignKey("Moniteur")]
        public int MoniteurId { get; set; }
        public Moniteur Moniteur { get; set; }

        [ForeignKey("Voiture")]
        public int VoitureId { get; set; }
        public Voiture Voiture { get; set; }
    }
}