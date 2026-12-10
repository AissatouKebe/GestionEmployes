using GestionEmployes.Dtos;
using GestionEmployes.Entities;
using GestionEmployes.Repositories;

namespace GestionEmployes.Services;

public class DepartementService : IDepartementService
{
    private readonly IDepartementRepository _repository;

    public DepartementService(IDepartementRepository repository)
    {
        _repository = repository;
    }

    public Departement Creer(DepartementCreateDTO dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Nom))
            throw new ArgumentException("Le nom du département est obligatoire.");

        if (string.IsNullOrWhiteSpace(dto.Localisation))
            throw new ArgumentException("La localisation du département est obligatoire.");

        var departement = new Departement
        {
            Nom = dto.Nom.Trim(),
            Localisation = dto.Localisation.Trim()
        };

        _repository.Ajouter(departement);
        return departement;
    }


    public IReadOnlyList<Departement> Lister() => _repository.ObtenirTous();

    public void Supprimer(int id)
    {
        var departement = _repository.ObtenirParId(id)
            ?? throw new KeyNotFoundException($"Aucun département avec l'id {id}.");

        // Règle de gestion : un département non vide ne peut pas être supprimé
        if (departement.Employes.Count > 0)
            throw new InvalidOperationException(
                "Impossible de supprimer un département qui contient des employés.");

        _repository.Supprimer(departement);
    }
}