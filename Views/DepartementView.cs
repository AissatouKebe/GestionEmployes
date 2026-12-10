using GestionEmployes.Dtos;
using GestionEmployes.Services;

namespace GestionEmployes.Views;

public class DepartementView
{
    private readonly IDepartementService _service;

    public DepartementView(IDepartementService service)
    {
        _service = service;
    }

    public void Afficher()
    {
        bool retour = false;

        while (!retour)
        {
            Console.WriteLine();
            Console.WriteLine("=== DÉPARTEMENTS ===");
            Console.WriteLine("1. Créer");
            Console.WriteLine("2. Lister");
            Console.WriteLine("3. Supprimer");
            Console.WriteLine("0. Retour");
            Console.Write("Votre choix : ");

            switch (Console.ReadLine())
            {
                case "1": Creer(); break;
                case "2": Lister(); break;
                case "3": Supprimer(); break;
                case "0": retour = true; break;
                default: Console.WriteLine("Choix invalide."); break;
            }
        }
    }

    private void Creer()
    {
        Console.Write("Nom : ");
        string nom = Console.ReadLine() ?? string.Empty;

        Console.Write("Localisation : ");
        string localisation = Console.ReadLine() ?? string.Empty;

        try
        {
            var departement = _service.Creer(new DepartementCreateDTO
            {
                Nom = nom,
                Localisation = localisation
            });
            Console.WriteLine($"Département créé avec l'id {departement.Id}.");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Erreur : {ex.Message}");
        }
    }

    private void Lister()
    {
        var departements = _service.Lister();

        if (departements.Count == 0)
        {
            Console.WriteLine("Aucun département.");
            return;
        }

        Console.WriteLine($"{"Id",-5}{"Nom",-20}{"Localisation",-20}Effectif");
        foreach (var d in departements)
        {
            Console.WriteLine($"{d.Id,-5}{d.Nom,-20}{d.Localisation,-20}{d.Employes.Count}");
        }
    }

    private void Supprimer()
    {
        Console.Write("Id du département à supprimer : ");

        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("Id invalide.");
            return;
        }

        try
        {
            _service.Supprimer(id);
            Console.WriteLine("Département supprimé.");
        }
        catch (Exception ex) when (ex is KeyNotFoundException or InvalidOperationException)
        {
            Console.WriteLine($"Erreur : {ex.Message}");
        }
    }
}