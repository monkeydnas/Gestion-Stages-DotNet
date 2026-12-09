using System;
using System.Collections.Generic;

namespace GestionStageEtudiant.API.Models;

public partial class Administrateur
{
    public int IdAdmin { get; set; }

    public string Nom { get; set; } = null!;

    public string Prenom { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string MotDePasse { get; set; } = null!;

    public virtual ICollection<Convention> Conventions { get; set; } = new List<Convention>();

    public virtual ICollection<RapportStage> RapportStages { get; set; } = new List<RapportStage>();
}
