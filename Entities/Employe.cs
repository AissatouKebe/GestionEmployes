namespace GestionEmployes.Entities;

public abstract class Employe
{
    private decimal _salaireBase;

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

    public int? DepartementId { get; set; }
    public Departement? Departement { get; set; }
    
    public abstract TypeEmploye Type { get; }

    public abstract decimal CalculerSalaire();
}