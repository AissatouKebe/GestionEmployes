namespace GestionEmployes.Entities;

public class Developpeur : Employe
{
    private int _niveau;

    public string LangagePrincipal { get; set; } = string.Empty;

    public int Niveau
    {
        get => _niveau;
        set
        {
            if (value < 1 || value > 3)
                throw new ArgumentException("Le niveau doit être compris entre 1 et 3.");
            _niveau = value;
        }
    }

    public override TypeEmploye Type => TypeEmploye.Developpeur;

    public override decimal CalculerSalaire()
    {
        return SalaireBase * (1 + 0.05m * Niveau);
    }
}