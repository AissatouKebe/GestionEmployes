namespace GestionEmployes.Entities;

public class Manager : Employe
{
    private const decimal PrimeParEmploye = 10_000m;

    public decimal Prime { get; set; }

    public override TypeEmploye Type => TypeEmploye.Manager;

    public override decimal CalculerSalaire()
    {
        int nbEmployes = Departement?.Employes.Count(e => !ReferenceEquals(e, this)) ?? 0;
        return SalaireBase + Prime + PrimeParEmploye * nbEmployes;
    }
}