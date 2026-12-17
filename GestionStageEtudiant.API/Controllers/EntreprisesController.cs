using GestionStageEtudiant.API.DTOs;
using GestionStageEtudiant.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestionStageEtudiant.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EntreprisesController : ControllerBase
{
    private readonly AppDbContext _context;

    public EntreprisesController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<EntrepriseResponseDto>>> GetAll()
    {
        var items = await _context.Entreprises.AsNoTracking().Select(x => new EntrepriseResponseDto
        {
            IdEntreprise = x.IdEntreprise,
            Nom = x.Nom,
            Adresse = x.Adresse,
            Email = x.Email,
            Telephone = x.Telephone,
        }).ToListAsync();
        return Ok(items);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<EntrepriseResponseDto>> GetById(int id)
    {
        var item = await _context.Entreprises.AsNoTracking().Where(x => x.IdEntreprise == id).Select(x => new EntrepriseResponseDto
        {
            IdEntreprise = x.IdEntreprise,
            Nom = x.Nom,
            Adresse = x.Adresse,
            Email = x.Email,
            Telephone = x.Telephone,
        }).FirstOrDefaultAsync();
        if (item == null) return NotFound();
        return Ok(item);
    }

    [HttpPost]
    public async Task<ActionResult<EntrepriseResponseDto>> Create(EntrepriseCreateDto dto)
    {
        var item = new Entreprise
        {
            Nom = dto.Nom,
            Adresse = dto.Adresse,
            Email = dto.Email,
            Telephone = dto.Telephone,
        };
        _context.Entreprises.Add(item);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = item.IdEntreprise }, new EntrepriseResponseDto
        {
            IdEntreprise = item.IdEntreprise,
            Nom = item.Nom,
            Adresse = item.Adresse,
            Email = item.Email,
            Telephone = item.Telephone,
        });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, EntrepriseUpdateDto dto)
    {
        var item = await _context.Entreprises.FindAsync(id);
        if (item == null) return NotFound();
        item.Nom = dto.Nom;
        item.Adresse = dto.Adresse;
        item.Email = dto.Email;
        item.Telephone = dto.Telephone;
        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await _context.Entreprises.FindAsync(id);
        if (item == null) return NotFound();
        _context.Entreprises.Remove(item);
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