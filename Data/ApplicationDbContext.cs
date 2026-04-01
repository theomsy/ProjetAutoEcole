using Microsoft.EntityFrameworkCore;
using ProjetAutoEcole.Mvc.Models;

namespace ProjetAutoEcole.Mvc.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        // --- LISTE DES TABLES DE LA BASE DE DONNÉES ---
        public DbSet<Eleve> Eleves { get; set; }
        public DbSet<Moniteur> Moniteurs { get; set; } 
        public DbSet<ModeleVoiture> ModelesVoiture { get; set; }
        public DbSet<Voiture> Voitures { get; set; }
        public DbSet<Lecon> Lecons { get; set; }
        public DbSet<Facturation> Facturations { get; set; }
        public DbSet<Mois> Mois { get; set; }
    }
}