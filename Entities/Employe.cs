using GestionEmployes.Patterns;

namespace GestionEmployes.Entities;

public abstract class Employe
{
    private decimal _salaireBase;
    private readonly ICalculSalaireStrategie _strategie;

    // La classe fille fournit son type et sa stratégie via base(...)
    protected Employe(TypeEmploye type, ICalculSalaireStrategie strategie)
    {
        Type = type;
        _strategie = strategie;
    }

    public int Id { get; set; }
    public string Matricule { get; set; } = string.Empty;
    public string Nom { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;

    public decimal SalaireBase
    {
        get => _salaireBase;
        set
        {
            if (value <= 0)
                throw new ArgumentException("Le salaire de base doit être strictement positif.");
            _salaireBase = value;
        }
    }

    // Nullable : un employé existe avant d'être affecté
    public int? DepartementId { get; set; }
    public Departement? Departement { get; set; }

    // Getter seul : figé à l'instanciation
    public TypeEmploye Type { get; }

    // Factorisé dans le parent : la règle est dans la stratégie
    public decimal CalculerSalaire() => _strategie.CalculerSalaire(this);
}