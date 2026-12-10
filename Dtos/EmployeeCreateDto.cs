using GestionEmployes.Entities;

namespace GestionEmployes.Dtos;

// Pas d'Id (mode create), pas de matricule (généré par le service)
public class EmployeeCreateDTO
{
    // Champs communs : toujours présents
    public string Nom { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public decimal SalaireBase { get; set; }
    public TypeEmploye Type { get; set; }

    // On garde l'ID du département, pas l'objet
    public int? DepartementId { get; set; }

    // Champs spécifiques : nullables, renseignés selon le type
    public string? LangagePrincipal { get; set; }
    public int? Niveau { get; set; }
    public decimal? Prime { get; set; }
    public string? Ecole { get; set; }
    public int? DureeMois { get; set; }
}