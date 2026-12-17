using GestionStageEtudiant.API.DTOs;
using GestionStageEtudiant.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestionStageEtudiant.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AdministrateursController : ControllerBase
{
    private readonly AppDbContext _context;

    public AdministrateursController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<AdministrateurResponseDto>>> GetAll()
    {
        var items = await _context.Administrateurs.AsNoTracking().Select(x => new AdministrateurResponseDto
        {
            IdAdmin = x.IdAdmin,
            Nom = x.Nom,
            Prenom = x.Prenom,
            Email = x.Email,
        }).ToListAsync();
        return Ok(items);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<AdministrateurResponseDto>> GetById(int id)
    {
        var item = await _context.Administrateurs.AsNoTracking().Where(x => x.IdAdmin == id).Select(x => new AdministrateurResponseDto
        {
            IdAdmin = x.IdAdmin,
            Nom = x.Nom,
            Prenom = x.Prenom,
            Email = x.Email,
        }).FirstOrDefaultAsync();
        if (item == null) return NotFound();
        return Ok(item);
    }

    [HttpPost]
    public async Task<ActionResult<AdministrateurResponseDto>> Create(AdministrateurCreateDto dto)
    {
        var item = new Administrateur
        {
            Nom = dto.Nom,
            Prenom = dto.Prenom,
            Email = dto.Email,
            MotDePasse = dto.MotDePasse,
        };
        _context.Administrateurs.Add(item);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = item.IdAdmin }, new AdministrateurResponseDto
        {
            IdAdmin = item.IdAdmin,
            Nom = item.Nom,
            Prenom = item.Prenom,
            Email = item.Email,
        });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, AdministrateurUpdateDto dto)
    {
        var item = await _context.Administrateurs.FindAsync(id);
        if (item == null) return NotFound();
        item.Nom = dto.Nom;
        item.Prenom = dto.Prenom;
        item.Email = dto.Email;
        item.MotDePasse = dto.MotDePasse;
        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await _context.Administrateurs.FindAsync(id);
        if (item == null) return NotFound();
        _context.Administrateurs.Remove(item);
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