using GestionEmployes.Entities;

namespace GestionEmployes.Repositories;

public class DepartementRepositoryMemoire : IDepartementRepository
{
    private readonly List<Departement> _departements = new();
    private int _prochainId = 1;

    public void Ajouter(Departement departement)
    {
        // Comme une base de données : c'est le repository qui attribue l'Id
        departement.Id = _prochainId++;
        _departements.Add(departement);
    }

    // Copie de la liste : l'extérieur ne peut pas modifier le stockage interne
    public IReadOnlyList<Departement> ObtenirTous() => _departements.ToList();

    public Departement? ObtenirParId(int id) => _departements.FirstOrDefault(d => d.Id == id);

    public void Supprimer(Departement departement) => _departements.Remove(departement);
}