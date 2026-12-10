using GestionEmployes.Patterns;

namespace GestionEmployes.Entities;

public class Stagiaire : Employe
{
    public Stagiaire(ICalculSalaireStrategie strategie)
        : base(TypeEmploye.Stagiaire, strategie)
    {
    }

    public string Ecole { get; set; } = string.Empty;
    public int DureeMois { get; set; }
}