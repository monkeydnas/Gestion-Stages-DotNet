using System;
using System.Collections.Generic;

namespace GestionStageEtudiant.API.Models;

public partial class Etudiant
{
    public int IdEtudiant { get; set; }

    public string Nom { get; set; } = null!;

    public string Prenom { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string MotDePasse { get; set; } = null!;

    public virtual ICollection<Candidature> Candidatures { get; set; } = new List<Candidature>();

    public virtual ICollection<Convention> Conventions { get; set; } = new List<Convention>();

    public virtual ICollection<RapportStage> RapportStages { get; set; } = new List<RapportStage>();
}
