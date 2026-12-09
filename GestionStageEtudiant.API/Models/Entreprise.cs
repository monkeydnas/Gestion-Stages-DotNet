using System;
using System.Collections.Generic;

namespace GestionStageEtudiant.API.Models;

public partial class Entreprise
{
    public int IdEntreprise { get; set; }

    public string Nom { get; set; } = null!;

    public string Adresse { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Telephone { get; set; } = null!;

    public virtual ICollection<Convention> Conventions { get; set; } = new List<Convention>();

    public virtual ICollection<Offre> Offres { get; set; } = new List<Offre>();
}
