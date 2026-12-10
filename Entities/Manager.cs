using GestionEmployes.Patterns;

namespace GestionEmployes.Entities;

public class Manager : Employe
{
    public Manager(ICalculSalaireStrategie strategie)
        : base(TypeEmploye.Manager, strategie)
    {
    }

    public decimal Prime { get; set; }
}