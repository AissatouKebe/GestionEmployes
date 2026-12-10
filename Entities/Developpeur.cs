using GestionEmployes.Patterns;

namespace GestionEmployes.Entities;

public class Developpeur : Employe
{
    private int _niveau;

    public Developpeur(ICalculSalaireStrategie strategie)
        : base(TypeEmploye.Developpeur, strategie)
    {
    }

    public string LangagePrincipal { get; set; } = string.Empty;

    public int Niveau
    {
        get => _niveau;
        set
        {
            var config = AppConfig.Instance;
            if (value < config.NiveauMin || value > config.NiveauMax)
                throw new ArgumentException(
                    $"Le niveau doit être compris entre {config.NiveauMin} et {config.NiveauMax}.");
            _niveau = value;
        }
    }
}