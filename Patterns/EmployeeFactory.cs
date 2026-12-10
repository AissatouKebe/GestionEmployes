using GestionEmployes.Dtos;
using GestionEmployes.Entities;

namespace GestionEmployes.Patterns;

public static class EmployeeFactory
{
    public static Employe CreateEmployee(EmployeeCreateDTO dto)
    {
        // Champs spécifiques + stratégie injectée selon le type
        Employe employe = dto.Type switch
        {
            TypeEmploye.Developpeur => new Developpeur(new CalculSalaireDeveloppeur())
            {
                LangagePrincipal = dto.LangagePrincipal
                    ?? throw new ArgumentException("Le langage principal est obligatoire pour un développeur."),
                Niveau = dto.Niveau
                    ?? throw new ArgumentException("Le niveau est obligatoire pour un développeur.")
            },

            TypeEmploye.Manager => new Manager(new CalculSalaireManager())
            {
                Prime = dto.Prime
                    ?? throw new ArgumentException("La prime est obligatoire pour un manager.")
            },

            TypeEmploye.Stagiaire => new Stagiaire(new CalculSalaireStagiaire())
            {
                Ecole = dto.Ecole
                    ?? throw new ArgumentException("L'école est obligatoire pour un stagiaire."),
                DureeMois = dto.DureeMois
                    ?? throw new ArgumentException("La durée du stage est obligatoire pour un stagiaire.")

            },

            _ => throw new ArgumentOutOfRangeException(nameof(dto), dto.Type, "Type d'employé inconnu.")
        };

        // Champs communs
        employe.Nom = dto.Nom;
        employe.Email = dto.Email;
        employe.SalaireBase = dto.SalaireBase;
        employe.DepartementId = dto.DepartementId;

        return employe;
    }
}