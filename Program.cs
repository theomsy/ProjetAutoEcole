using Microsoft.EntityFrameworkCore;
using ProjetAutoEcole.Mvc.Data;

// 1. Initialisation du constructeur de l'application
var builder = WebApplication.CreateBuilder(args);

// 2. Ajout des services MVC (Indispensable pour que les Controllers et les Views fonctionnent)
builder.Services.AddControllersWithViews();

// 3. Configuration de la base de données MySQL
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

// 4. Construction de l'application
var app = builder.Build();

// 5. Configuration du pipeline HTTP (Comment l'application gère les requêtes web)
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // La valeur HSTS par défaut est de 30 jours.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles(); // Permet de lire les fichiers CSS, JS et images du dossier wwwroot

app.UseRouting();

app.UseAuthorization();

// 6. Configuration de la route par défaut (L'URL de base pointera vers HomeController)
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// 7. Lancement de l'application
app.Run();