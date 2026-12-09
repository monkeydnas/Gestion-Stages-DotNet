using System;
using System.Collections.Generic;

namespace GestionStageEtudiant.API.Models;

public partial class Offre
{
    public int IdOffre { get; set; }

    public string Titre { get; set; } = null!;

    public string Description { get; set; } = null!;

    public DateOnly DateDebut { get; set; }

    public int Duree { get; set; }

    public string Statut { get; set; } = null!;

    public int IdEntreprise { get; set; }

    public virtual ICollection<Candidature> Candidatures { get; set; } = new List<Candidature>();

    public virtual Entreprise IdEntrepriseNavigation { get; set; } = null!;
}
