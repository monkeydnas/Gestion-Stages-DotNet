using System;
using System.Collections.Generic;

namespace GestionStageEtudiant.API.Models;

public partial class RapportStage
{
    public int IdRapport { get; set; }

    public string Titre { get; set; } = null!;

    public string Contenu { get; set; } = null!;

    public DateOnly DateDepot { get; set; }

    public string Statut { get; set; } = null!;

    public int IdEtudiant { get; set; }

    public int IdAdministrateur { get; set; }

    public virtual Administrateur IdAdministrateurNavigation { get; set; } = null!;

    public virtual Etudiant IdEtudiantNavigation { get; set; } = null!;
}
