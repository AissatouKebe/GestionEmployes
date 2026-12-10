using GestionEmployes.Entities;

namespace GestionEmployes.Patterns;

public class CalculSalaireStagiaire : ICalculSalaireStrategie
{
    public decimal CalculerSalaire(Employe employe)
    {
        if (employe is not Stagiaire)
            throw new ArgumentException("Cette stratégie ne s'applique qu'à un Stagiaire.");

        // Indemnité fixe
        return AppConfig.Instance.IndemniteStagiaire;
    }
}