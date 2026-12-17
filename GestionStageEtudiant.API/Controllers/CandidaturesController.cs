using GestionStageEtudiant.API.DTOs;
using GestionStageEtudiant.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestionStageEtudiant.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CandidaturesController : ControllerBase
{
    private readonly AppDbContext _context;

    public CandidaturesController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<CandidatureResponseDto>>> GetAll()
    {
        var items = await _context.Candidatures.AsNoTracking().Select(x => new CandidatureResponseDto
        {
            IdCandidature = x.IdCandidature,
            DateCandidature = x.DateCandidature,
            Statut = x.Statut,
            IdEtudiant = x.IdEtudiant,
            IdOffre = x.IdOffre,
        }).ToListAsync();
        return Ok(items);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CandidatureResponseDto>> GetById(int id)
    {
        var item = await _context.Candidatures.AsNoTracking().Where(x => x.IdCandidature == id).Select(x => new CandidatureResponseDto
        {
            IdCandidature = x.IdCandidature,
            DateCandidature = x.DateCandidature,
            Statut = x.Statut,
            IdEtudiant = x.IdEtudiant,
            IdOffre = x.IdOffre,
        }).FirstOrDefaultAsync();
        if (item == null) return NotFound();
        return Ok(item);
    }

    [HttpPost]
    public async Task<ActionResult<CandidatureResponseDto>> Create(CandidatureCreateDto dto)
    {
        if (!await _context.Etudiants.AnyAsync(x => x.IdEtudiant == dto.IdEtudiant)) return BadRequest("IdEtudiant inexistant.");
        if (!await _context.Offres.AnyAsync(x => x.IdOffre == dto.IdOffre)) return BadRequest("IdOffre inexistant.");
        var item = new Candidature
        {
            DateCandidature = dto.DateCandidature,
            Statut = dto.Statut,
            IdEtudiant = dto.IdEtudiant,
            IdOffre = dto.IdOffre,
        };
        _context.Candidatures.Add(item);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = item.IdCandidature }, new CandidatureResponseDto
        {
            IdCandidature = item.IdCandidature,
            DateCandidature = item.DateCandidature,
            Statut = item.Statut,
            IdEtudiant = item.IdEtudiant,
            IdOffre = item.IdOffre,
        });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, CandidatureUpdateDto dto)
    {
        var item = await _context.Candidatures.FindAsync(id);
        if (item == null) return NotFound();
        if (!await _context.Etudiants.AnyAsync(x => x.IdEtudiant == dto.IdEtudiant)) return BadRequest("IdEtudiant inexistant.");
        if (!await _context.Offres.AnyAsync(x => x.IdOffre == dto.IdOffre)) return BadRequest("IdOffre inexistant.");
        item.DateCandidature = dto.DateCandidature;
        item.Statut = dto.Statut;
        item.IdEtudiant = dto.IdEtudiant;
        item.IdOffre = dto.IdOffre;
        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await _context.Candidatures.FindAsync(id);
        if (item == null) return NotFound();
        _context.Candidatures.Remove(item);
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