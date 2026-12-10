namespace GestionEmployes.Views;

public class MenuPrincipal
{
    private readonly DepartementView _departementView;

    public MenuPrincipal(DepartementView departementView)
    {
        _departementView = departementView;
    }

    public void Afficher()
    {
        bool quitter = false;

        while (!quitter)
        {
            Console.WriteLine();
            Console.WriteLine("=== GESTION DES EMPLOYÉS ===");
            Console.WriteLine("1. Départements (créer, lister, supprimer)");
            Console.WriteLine("2. Employés (ajouter, lister, fiche détaillée)");
            Console.WriteLine("3. Affectation (rattacher ou muter)");
            Console.WriteLine("4. Recherche (nom, département, type)");
            Console.WriteLine("5. Rapports (masse salariale, mieux payé, effectifs par type)");
            Console.WriteLine("0. Quitter");
            Console.Write("Votre choix : ");

            switch (Console.ReadLine())
            {
                case "1": _departementView.Afficher(); break;
                case "2":
                case "3":

                case "4":
                case "5": Console.WriteLine("Pas encore disponible."); break;
                case "0": quitter = true; break;
                default: Console.WriteLine("Choix invalide."); break;
            }
        }
    }
}