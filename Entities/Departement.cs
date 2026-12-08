namespace GestionEmployes.Entities;

public class Departement
{
    public int Id { get; set; }
    public string Nom { get; set; } = string.Empty;
    public string Localisation { get; set; } = string.Empty;

    public List<Employe> Employes { get; set; } = new();
}