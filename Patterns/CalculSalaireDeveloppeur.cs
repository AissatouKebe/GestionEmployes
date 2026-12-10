using GestionEmployes.Entities;

namespace GestionEmployes.Patterns;

public class CalculSalaireDeveloppeur : ICalculSalaireStrategie
{
    public decimal CalculerSalaire(Employe employe)
    {
        if (employe is not Developpeur dev)
            throw new ArgumentException("Cette stratégie ne s'applique qu'à un Developpeur.");

        // Salaire de base × (1 + 0,05 × niveau)
        return dev.SalaireBase * (1 + AppConfig.Instance.TauxParNiveau * dev.Niveau);
    }
}