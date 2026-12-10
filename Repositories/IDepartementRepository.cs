using GestionEmployes.Entities;

namespace GestionEmployes.Repositories;

public interface IDepartementRepository
{
    void Ajouter(Departement departement);
    IReadOnlyList<Departement> ObtenirTous();
    Departement? ObtenirParId(int id);
    void Supprimer(Departement departement);
}