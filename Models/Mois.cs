using System.ComponentModel.DataAnnotations;

namespace ProjetAutoEcole.Mvc.Models
{
    public class Mois
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(20)]
        public string NomMois { get; set; }

        [Required]
        public int Annee { get; set; }
    }
}