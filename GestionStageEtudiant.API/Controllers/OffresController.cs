using GestionStageEtudiant.API.DTOs;
using GestionStageEtudiant.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestionStageEtudiant.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OffresController : ControllerBase
{
    private readonly AppDbContext _context;

    public OffresController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<{ent}ResponseDto>>> GetAll()
    {
        var items = await _context.Offres.AsNoTracking().Select(x => new OffreResponseDto
        {
            IdOffre = x.IdOffre,
            Titre = x.Titre,
            Description = x.Description,
            DateDebut = x.DateDebut,
            Duree = x.Duree,
            Statut = x.Statut,
            IdEntreprise = x.IdEntreprise,
        }).ToListAsync();
        return Ok(items);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<OffreResponseDto>> GetById(int id)
    {
        var item = await _context.Offres.AsNoTracking().Where(x => x.IdOffre == id).Select(x => new OffreResponseDto
        {
            IdOffre = x.IdOffre,
            Titre = x.Titre,
            Description = x.Description,
            DateDebut = x.DateDebut,
            Duree = x.Duree,
            Statut = x.Statut,
            IdEntreprise = x.IdEntreprise,
        }).FirstOrDefaultAsync();
        if (item == null) return NotFound();
        return Ok(item);
    }

    [HttpPost]
    public async Task<ActionResult<OffreResponseDto>> Create(OffreCreateDto dto)
    {
        if (!await _context.Entreprises.AnyAsync(x => x.IdEntreprise == dto.IdEntreprise)) return BadRequest("IdEntreprise inexistant.");
        var item = new Offre
        {
            Titre = dto.Titre,
            Description = dto.Description,
            DateDebut = dto.DateDebut,
            Duree = dto.Duree,
            Statut = dto.Statut,
            IdEntreprise = dto.IdEntreprise,
        };
        _context.Offres.Add(item);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = item.IdOffre }, new OffreResponseDto
        {
            IdOffre = item.IdOffre,
            Titre = item.Titre,
            Description = item.Description,
            DateDebut = item.DateDebut,
            Duree = item.Duree,
            Statut = item.Statut,
            IdEntreprise = item.IdEntreprise,
        });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, OffreUpdateDto dto)
    {
        var item = await _context.Offres.FindAsync(id);
        if (item == null) return NotFound();
        if (!await _context.Entreprises.AnyAsync(x => x.IdEntreprise == dto.IdEntreprise)) return BadRequest("IdEntreprise inexistant.");
        item.Titre = dto.Titre;
        item.Description = dto.Description;
        item.DateDebut = dto.DateDebut;
        item.Duree = dto.Duree;
        item.Statut = dto.Statut;
        item.IdEntreprise = dto.IdEntreprise;
        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await _context.Offres.FindAsync(id);
        if (item == null) return NotFound();
        _context.Offres.Remove(item);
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
