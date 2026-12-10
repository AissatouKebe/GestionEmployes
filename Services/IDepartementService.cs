using GestionEmployes.Dtos;
using GestionEmployes.Entities;

namespace GestionEmployes.Services;

public interface IDepartementService
{
    Departement Creer(DepartementCreateDTO dto);
    IReadOnlyList<Departement> Lister();
    void Supprimer(int id);
}