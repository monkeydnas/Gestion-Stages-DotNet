using System;
using System.Collections.Generic;

namespace GestionStageEtudiant.API.Models;

public partial class Candidature
{
    public int IdCandidature { get; set; }

    public DateOnly DateCandidature { get; set; }

    public string Statut { get; set; } = null!;

    public int IdEtudiant { get; set; }

    public int IdOffre { get; set; }

    public virtual Etudiant IdEtudiantNavigation { get; set; } = null!;

    public virtual Offre IdOffreNavigation { get; set; } = null!;
}
