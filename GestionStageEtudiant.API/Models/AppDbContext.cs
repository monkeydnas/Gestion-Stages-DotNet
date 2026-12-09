using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace GestionStageEtudiant.API.Models;

public partial class AppDbContext : DbContext
{
    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Administrateur> Administrateurs { get; set; }

    public virtual DbSet<Candidature> Candidatures { get; set; }

    public virtual DbSet<Convention> Conventions { get; set; }

    public virtual DbSet<Entreprise> Entreprises { get; set; }

    public virtual DbSet<Etudiant> Etudiants { get; set; }

    public virtual DbSet<Offre> Offres { get; set; }

    public virtual DbSet<RapportStage> RapportStages { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Administrateur>(entity =>
        {
            entity.HasKey(e => e.IdAdmin).HasName("PK__Administ__B2C3ADE56F491AFF");

            entity.ToTable("Administrateur");

            entity.HasIndex(e => e.Email, "UQ__Administ__AB6E61642AE07523").IsUnique();

            entity.Property(e => e.IdAdmin).HasColumnName("idAdmin");
            entity.Property(e => e.Email)
                .HasMaxLength(150)
                .HasColumnName("email");
            entity.Property(e => e.MotDePasse)
                .HasMaxLength(255)
                .HasColumnName("motDePasse");
            entity.Property(e => e.Nom)
                .HasMaxLength(100)
                .HasColumnName("nom");
            entity.Property(e => e.Prenom)
                .HasMaxLength(100)
                .HasColumnName("prenom");
        });

        modelBuilder.Entity<Candidature>(entity =>
        {
            entity.HasKey(e => e.IdCandidature).HasName("PK__Candidat__112142B64B677BBD");

            entity.ToTable("Candidature");

            entity.Property(e => e.IdCandidature).HasColumnName("idCandidature");
            entity.Property(e => e.DateCandidature).HasColumnName("dateCandidature");
            entity.Property(e => e.IdEtudiant).HasColumnName("idEtudiant");
            entity.Property(e => e.IdOffre).HasColumnName("idOffre");
            entity.Property(e => e.Statut)
                .HasMaxLength(50)
                .HasDefaultValue("En attente")
                .HasColumnName("statut");

            entity.HasOne(d => d.IdEtudiantNavigation).WithMany(p => p.Candidatures)
                .HasForeignKey(d => d.IdEtudiant)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Candidatu__idEtu__4F7CD00D");

            entity.HasOne(d => d.IdOffreNavigation).WithMany(p => p.Candidatures)
                .HasForeignKey(d => d.IdOffre)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Candidatu__idOff__5070F446");
        });

        modelBuilder.Entity<Convention>(entity =>
        {
            entity.HasKey(e => e.IdConvention).HasName("PK__Conventi__8A41FC48A2A582F5");

            entity.ToTable("Convention");

            entity.Property(e => e.IdConvention).HasColumnName("idConvention");
            entity.Property(e => e.DateCreation).HasColumnName("dateCreation");
            entity.Property(e => e.DateDebut).HasColumnName("dateDebut");
            entity.Property(e => e.DateFin).HasColumnName("dateFin");
            entity.Property(e => e.IdAdministrateur).HasColumnName("idAdministrateur");
            entity.Property(e => e.IdEntreprise).HasColumnName("idEntreprise");
            entity.Property(e => e.IdEtudiant).HasColumnName("idEtudiant");
            entity.Property(e => e.Statut)
                .HasMaxLength(50)
                .HasDefaultValue("En cours")
                .HasColumnName("statut");

            entity.HasOne(d => d.IdAdministrateurNavigation).WithMany(p => p.Conventions)
                .HasForeignKey(d => d.IdAdministrateur)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Conventio__idAdm__45F365D3");

            entity.HasOne(d => d.IdEntrepriseNavigation).WithMany(p => p.Conventions)
                .HasForeignKey(d => d.IdEntreprise)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Conventio__idEnt__46E78A0C");

            entity.HasOne(d => d.IdEtudiantNavigation).WithMany(p => p.Conventions)
                .HasForeignKey(d => d.IdEtudiant)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Conventio__idEtu__44FF419A");
        });

        modelBuilder.Entity<Entreprise>(entity =>
        {
            entity.HasKey(e => e.IdEntreprise).HasName("PK__Entrepri__4F0FFD98A38EF557");

            entity.ToTable("Entreprise");

            entity.HasIndex(e => e.Email, "UQ__Entrepri__AB6E61641C4C856E").IsUnique();

            entity.Property(e => e.IdEntreprise).HasColumnName("idEntreprise");
            entity.Property(e => e.Adresse)
                .HasMaxLength(255)
                .HasColumnName("adresse");
            entity.Property(e => e.Email)
                .HasMaxLength(150)
                .HasColumnName("email");
            entity.Property(e => e.Nom)
                .HasMaxLength(150)
                .HasColumnName("nom");
            entity.Property(e => e.Telephone)
                .HasMaxLength(20)
                .HasColumnName("telephone");
        });

        modelBuilder.Entity<Etudiant>(entity =>
        {
            entity.HasKey(e => e.IdEtudiant).HasName("PK__Etudiant__F736CBBBEF2F23A0");

            entity.ToTable("Etudiant");

            entity.HasIndex(e => e.Email, "UQ__Etudiant__AB6E6164EFACFE8A").IsUnique();

            entity.Property(e => e.IdEtudiant).HasColumnName("idEtudiant");
            entity.Property(e => e.Email)
                .HasMaxLength(150)
                .HasColumnName("email");
            entity.Property(e => e.MotDePasse)
                .HasMaxLength(255)
                .HasColumnName("motDePasse");
            entity.Property(e => e.Nom)
                .HasMaxLength(100)
                .HasColumnName("nom");
            entity.Property(e => e.Prenom)
                .HasMaxLength(100)
                .HasColumnName("prenom");
        });

        modelBuilder.Entity<Offre>(entity =>
        {
            entity.HasKey(e => e.IdOffre).HasName("PK__Offre__3ABC381CA53EB460");

            entity.ToTable("Offre");

            entity.Property(e => e.IdOffre).HasColumnName("idOffre");
            entity.Property(e => e.DateDebut).HasColumnName("dateDebut");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.Duree).HasColumnName("duree");
            entity.Property(e => e.IdEntreprise).HasColumnName("idEntreprise");
            entity.Property(e => e.Statut)
                .HasMaxLength(50)
                .HasDefaultValue("En attente")
                .HasColumnName("statut");
            entity.Property(e => e.Titre)
                .HasMaxLength(150)
                .HasColumnName("titre");

            entity.HasOne(d => d.IdEntrepriseNavigation).WithMany(p => p.Offres)
                .HasForeignKey(d => d.IdEntreprise)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Offre__idEntrepr__412EB0B6");
        });

        modelBuilder.Entity<RapportStage>(entity =>
        {
            entity.HasKey(e => e.IdRapport).HasName("PK__RapportS__0FC4D26071D9FC4E");

            entity.ToTable("RapportStage");

            entity.Property(e => e.IdRapport).HasColumnName("idRapport");
            entity.Property(e => e.Contenu).HasColumnName("contenu");
            entity.Property(e => e.DateDepot).HasColumnName("dateDepot");
            entity.Property(e => e.IdAdministrateur).HasColumnName("idAdministrateur");
            entity.Property(e => e.IdEtudiant).HasColumnName("idEtudiant");
            entity.Property(e => e.Statut)
                .HasMaxLength(50)
                .HasDefaultValue("En attente")
                .HasColumnName("statut");
            entity.Property(e => e.Titre)
                .HasMaxLength(150)
                .HasColumnName("titre");

            entity.HasOne(d => d.IdAdministrateurNavigation).WithMany(p => p.RapportStages)
                .HasForeignKey(d => d.IdAdministrateur)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__RapportSt__idAdm__4BAC3F29");

            entity.HasOne(d => d.IdEtudiantNavigation).WithMany(p => p.RapportStages)
                .HasForeignKey(d => d.IdEtudiant)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__RapportSt__idEtu__4AB81AF0");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
