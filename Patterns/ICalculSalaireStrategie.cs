using GestionEmployes.Entities;

namespace GestionEmployes.Patterns;

public interface ICalculSalaireStrategie
{
    decimal CalculerSalaire(Employe employe);
}