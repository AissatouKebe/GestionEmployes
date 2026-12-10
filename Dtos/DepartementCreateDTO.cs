namespace GestionEmployes.Dtos;

// Pas d'Id : il est attribué par le repository
public class DepartementCreateDTO
{
    public string Nom { get; set; } = string.Empty;
    public string Localisation { get; set; } = string.Empty;
}