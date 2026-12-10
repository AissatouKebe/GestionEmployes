namespace GestionEmployes.Entities;

public class Stagiaire : Employe
{
    private const decimal IndemniteFixe = 75_000m;

    public string Ecole { get; set; } = string.Empty;
    public int DureeMois { get; set; }
    
    public override TypeEmploye Type => TypeEmploye.Stagiaire;
    public override decimal CalculerSalaire()
    {
        return IndemniteFixe;
    }
}