using System;
using System.Collections.Generic;

namespace GestionStageEtudiant.API.Models;

public partial class Convention
{
    public int IdConvention { get; set; }

    public DateOnly DateCreation { get; set; }

    public DateOnly DateDebut { get; set; }

    public DateOnly DateFin { get; set; }

    public string Statut { get; set; } = null!;

    public int IdEtudiant { get; set; }

    public int IdAdministrateur { get; set; }

    public int IdEntreprise { get; set; }

    public virtual Administrateur IdAdministrateurNavigation { get; set; } = null!;

    public virtual Entreprise IdEntrepriseNavigation { get; set; } = null!;

    public virtual Etudiant IdEtudiantNavigation { get; set; } = null!;
}
