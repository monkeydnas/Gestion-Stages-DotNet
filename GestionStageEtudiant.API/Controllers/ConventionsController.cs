using GestionStageEtudiant.API.DTOs;
using GestionStageEtudiant.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestionStageEtudiant.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ConventionsController : ControllerBase
{
    private readonly AppDbContext _context;

    public ConventionsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ConventionResponseDto>>> GetAll()
    {
        var items = await _context.Conventions.AsNoTracking().Select(x => new ConventionResponseDto
        {
            IdConvention = x.IdConvention,
            DateCreation = x.DateCreation,
            DateDebut = x.DateDebut,
            DateFin = x.DateFin,
            Statut = x.Statut,
            IdEtudiant = x.IdEtudiant,
            IdAdministrateur = x.IdAdministrateur,
            IdEntreprise = x.IdEntreprise,
        }).ToListAsync();
        return Ok(items);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ConventionResponseDto>> GetById(int id)
    {
        var item = await _context.Conventions.AsNoTracking().Where(x => x.IdConvention == id).Select(x => new ConventionResponseDto
        {
            IdConvention = x.IdConvention,
            DateCreation = x.DateCreation,
            DateDebut = x.DateDebut,
            DateFin = x.DateFin,
            Statut = x.Statut,
            IdEtudiant = x.IdEtudiant,
            IdAdministrateur = x.IdAdministrateur,
            IdEntreprise = x.IdEntreprise,
        }).FirstOrDefaultAsync();
        if (item == null) return NotFound();
        return Ok(item);
    }

    [HttpPost]
    public async Task<ActionResult<ConventionResponseDto>> Create(ConventionCreateDto dto)
    {
        if (!await _context.Etudiants.AnyAsync(x => x.IdEtudiant == dto.IdEtudiant)) return BadRequest("IdEtudiant inexistant.");
        if (!await _context.Administrateurs.AnyAsync(x => x.IdAdmin == dto.IdAdministrateur)) return BadRequest("IdAdministrateur inexistant.");
        if (!await _context.Entreprises.AnyAsync(x => x.IdEntreprise == dto.IdEntreprise)) return BadRequest("IdEntreprise inexistant.");
        var item = new Convention
        {
            DateCreation = dto.DateCreation,
            DateDebut = dto.DateDebut,
            DateFin = dto.DateFin,
            Statut = dto.Statut,
            IdEtudiant = dto.IdEtudiant,
            IdAdministrateur = dto.IdAdministrateur,
            IdEntreprise = dto.IdEntreprise,
        };
        _context.Conventions.Add(item);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = item.IdConvention }, new ConventionResponseDto
        {
            IdConvention = item.IdConvention,
            DateCreation = item.DateCreation,
            DateDebut = item.DateDebut,
            DateFin = item.DateFin,
            Statut = item.Statut,
            IdEtudiant = item.IdEtudiant,
            IdAdministrateur = item.IdAdministrateur,
            IdEntreprise = item.IdEntreprise,
        });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, ConventionUpdateDto dto)
    {
        var item = await _context.Conventions.FindAsync(id);
        if (item == null) return NotFound();
        if (!await _context.Etudiants.AnyAsync(x => x.IdEtudiant == dto.IdEtudiant)) return BadRequest("IdEtudiant inexistant.");
        if (!await _context.Administrateurs.AnyAsync(x => x.IdAdmin == dto.IdAdministrateur)) return BadRequest("IdAdministrateur inexistant.");
        if (!await _context.Entreprises.AnyAsync(x => x.IdEntreprise == dto.IdEntreprise)) return BadRequest("IdEntreprise inexistant.");
        item.DateCreation = dto.DateCreation;
        item.DateDebut = dto.DateDebut;
        item.DateFin = dto.DateFin;
        item.Statut = dto.Statut;
        item.IdEtudiant = dto.IdEtudiant;
        item.IdAdministrateur = dto.IdAdministrateur;
        item.IdEntreprise = dto.IdEntreprise;
        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await _context.Conventions.FindAsync(id);
        if (item == null) return NotFound();
        _context.Conventions.Remove(item);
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