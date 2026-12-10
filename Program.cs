using System.Text;
using GestionEmployes.Repositories;
using GestionEmployes.Services;
using GestionEmployes.Views;

namespace GestionEmployes;

internal class Program
{
    private static void Main(string[] args)
    {
        // Pour afficher correctement les accents dans le terminal
        Console.OutputEncoding = Encoding.UTF8;

        // Assemblage des dépendances : repository -> service -> vue
        IDepartementRepository departementRepository = new DepartementRepositoryMemoire();
        IDepartementService departementService = new DepartementService(departementRepository);
        var departementView = new DepartementView(departementService);

        var menu = new MenuPrincipal(departementView);
        menu.Afficher();
    }
}