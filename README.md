# ProjetAutoEcole

Application web ASP.NET Core MVC pour la gestion d’une auto-école. Elle utilise MySQL pour stocker ses données.

## Prérequis

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- MySQL en cours d’exécution
- L’outil Entity Framework Core CLI (`dotnet-ef`)

## Configuration locale

Créez la base de données `projetautoecole_db` dans MySQL et configurez un compte dédié à l’application, avec uniquement les droits nécessaires sur cette base. N’utilisez pas le compte `root` pour l’application.

À la racine du projet, configurez la chaîne de connexion avec les secrets .NET :

```powershell
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "server=localhost;database=projetautoecole_db;user=autoecole_app;password=VOTRE_MOT_DE_PASSE;"
