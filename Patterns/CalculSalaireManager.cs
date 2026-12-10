using GestionEmployes.Entities;

namespace GestionEmployes.Patterns;

public class CalculSalaireManager : ICalculSalaireStrategie
{
    public decimal CalculerSalaire(Employe employe)
    {
        if (employe is not Manager manager)
            throw new ArgumentException("Cette stratégie ne s'applique qu'à un Manager.");

        // Effectif = 0 si le manager n'a pas de département
        int effectif = manager.Departement?.Employes.Count ?? 0;

        // Salaire de base + prime + 10 000 × effectif
        return manager.SalaireBase + manager.Prime + AppConfig.Instance.PrimeParEmploye * effectif;
    }
}