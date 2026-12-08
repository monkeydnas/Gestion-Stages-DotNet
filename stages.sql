CREATE DATABASE GestionnaireEtudiantDB;
GO
USE GestionnaireEtudiantDB;
GO

CREATE TABLE Etudiant (
    idEtudiant INT IDENTITY(1,1) PRIMARY KEY,
    nom NVARCHAR(100) NOT NULL,
    prenom NVARCHAR(100) NOT NULL,
    email NVARCHAR(150) NOT NULL UNIQUE,
    motDePasse NVARCHAR(255) NOT NULL
);

CREATE TABLE Administrateur (
    idAdmin INT IDENTITY(1,1) PRIMARY KEY,
    nom NVARCHAR(100) NOT NULL,
    prenom NVARCHAR(100) NOT NULL,
    email NVARCHAR(150) NOT NULL UNIQUE,
    motDePasse NVARCHAR(255) NOT NULL
);

CREATE TABLE Entreprise (
    idEntreprise INT IDENTITY(1,1) PRIMARY KEY,
    nom NVARCHAR(150) NOT NULL,
    adresse NVARCHAR(255) NOT NULL,
    email NVARCHAR(150) NOT NULL UNIQUE,
    telephone NVARCHAR(20) NOT NULL
);

CREATE TABLE Offre (
    idOffre INT IDENTITY(1,1) PRIMARY KEY,
    titre NVARCHAR(150) NOT NULL,
    description NVARCHAR(MAX) NOT NULL,
    dateDebut DATE NOT NULL,
    duree INT NOT NULL,
    statut NVARCHAR(50) NOT NULL DEFAULT 'En attente',
    idEntreprise INT NOT NULL,
    FOREIGN KEY (idEntreprise) REFERENCES Entreprise(idEntreprise)
);

CREATE TABLE Convention (
    idConvention INT IDENTITY(1,1) PRIMARY KEY,
    dateCreation DATE NOT NULL,
    dateDebut DATE NOT NULL,
    dateFin DATE NOT NULL,
    statut NVARCHAR(50) NOT NULL DEFAULT 'En cours',
    idEtudiant INT NOT NULL,
    idAdministrateur INT NOT NULL,
    idEntreprise INT NOT NULL,
    FOREIGN KEY (idEtudiant) REFERENCES Etudiant(idEtudiant),
    FOREIGN KEY (idAdministrateur) REFERENCES Administrateur(idAdmin),
    FOREIGN KEY (idEntreprise) REFERENCES Entreprise(idEntreprise)
);

CREATE TABLE RapportStage (
    idRapport INT IDENTITY(1,1) PRIMARY KEY,
    titre NVARCHAR(150) NOT NULL,
    contenu NVARCHAR(MAX) NOT NULL,
    dateDepot DATE NOT NULL,
    statut NVARCHAR(50) NOT NULL DEFAULT 'En attente',
    idEtudiant INT NOT NULL,
    idAdministrateur INT NOT NULL,
    FOREIGN KEY (idEtudiant) REFERENCES Etudiant(idEtudiant),
    FOREIGN KEY (idAdministrateur) REFERENCES Administrateur(idAdmin)
);

CREATE TABLE Candidature (
    idCandidature INT IDENTITY(1,1) PRIMARY KEY,
    dateCandidature DATE NOT NULL,
    statut NVARCHAR(50) NOT NULL DEFAULT 'En attente',
    idEtudiant INT NOT NULL,
    idOffre INT NOT NULL,
    FOREIGN KEY (idEtudiant) REFERENCES Etudiant(idEtudiant),
    FOREIGN KEY (idOffre) REFERENCES Offre(idOffre)
);