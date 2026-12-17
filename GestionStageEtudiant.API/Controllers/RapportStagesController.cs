using GestionStageEtudiant.API.DTOs;
using GestionStageEtudiant.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestionStageEtudiant.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RapportStagesController : ControllerBase
{
    private readonly AppDbContext _context;

    public RapportStagesController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<RapportStageResponseDto>>> GetAll()
    {
        var items = await _context.RapportStages.AsNoTracking().Select(x => new RapportStageResponseDto
        {
            IdRapport = x.IdRapport,
            Titre = x.Titre,
            Contenu = x.Contenu,
            DateDepot = x.DateDepot,
            Statut = x.Statut,
            IdEtudiant = x.IdEtudiant,
            IdAdministrateur = x.IdAdministrateur,
        }).ToListAsync();
        return Ok(items);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<RapportStageResponseDto>> GetById(int id)
    {
        var item = await _context.RapportStages.AsNoTracking().Where(x => x.IdRapport == id).Select(x => new RapportStageResponseDto
        {
            IdRapport = x.IdRapport,
            Titre = x.Titre,
            Contenu = x.Contenu,
            DateDepot = x.DateDepot,
            Statut = x.Statut,
            IdEtudiant = x.IdEtudiant,
            IdAdministrateur = x.IdAdministrateur,
        }).FirstOrDefaultAsync();
        if (item == null) return NotFound();
        return Ok(item);
    }

    [HttpPost]
    public async Task<ActionResult<RapportStageResponseDto>> Create(RapportStageCreateDto dto)
    {
        if (!await _context.Etudiants.AnyAsync(x => x.IdEtudiant == dto.IdEtudiant)) return BadRequest("IdEtudiant inexistant.");
        if (!await _context.Administrateurs.AnyAsync(x => x.IdAdmin == dto.IdAdministrateur)) return BadRequest("IdAdministrateur inexistant.");
        var item = new RapportStage
        {
            Titre = dto.Titre,
            Contenu = dto.Contenu,
            DateDepot = dto.DateDepot,
            Statut = dto.Statut,
            IdEtudiant = dto.IdEtudiant,
            IdAdministrateur = dto.IdAdministrateur,
        };
        _context.RapportStages.Add(item);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = item.IdRapport }, new RapportStageResponseDto
        {
            IdRapport = item.IdRapport,
            Titre = item.Titre,
            Contenu = item.Contenu,
            DateDepot = item.DateDepot,
            Statut = item.Statut,
            IdEtudiant = item.IdEtudiant,
            IdAdministrateur = item.IdAdministrateur,
        });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, RapportStageUpdateDto dto)
    {
        var item = await _context.RapportStages.FindAsync(id);
        if (item == null) return NotFound();
        if (!await _context.Etudiants.AnyAsync(x => x.IdEtudiant == dto.IdEtudiant)) return BadRequest("IdEtudiant inexistant.");
        if (!await _context.Administrateurs.AnyAsync(x => x.IdAdmin == dto.IdAdministrateur)) return BadRequest("IdAdministrateur inexistant.");
        item.Titre = dto.Titre;
        item.Contenu = dto.Contenu;
        item.DateDepot = dto.DateDepot;
        item.Statut = dto.Statut;
        item.IdEtudiant = dto.IdEtudiant;
        item.IdAdministrateur = dto.IdAdministrateur;
        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await _context.RapportStages.FindAsync(id);
        if (item == null) return NotFound();
        _context.RapportStages.Remove(item);
        try
        {
            await _context.SaveChangesAsync();
            return NoContent();
        }
        catch (DbUpdateException)
        {
            return Conflict("Suppression impossible : cet élément est utilisé par une autre donnée.");
        }
    }
}