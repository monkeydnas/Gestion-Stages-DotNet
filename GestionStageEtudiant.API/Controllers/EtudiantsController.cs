using GestionStageEtudiant.API.DTOs;
using GestionStageEtudiant.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestionStageEtudiant.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EtudiantsController : ControllerBase
{
    private readonly AppDbContext _context;

    public EtudiantsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<EtudiantResponseDto>>> GetAll()
    {
        var items = await _context.Etudiants.AsNoTracking().Select(x => new EtudiantResponseDto
        {
            IdEtudiant = x.IdEtudiant,
            Nom = x.Nom,
            Prenom = x.Prenom,
            Email = x.Email,
        }).ToListAsync();
        return Ok(items);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<EtudiantResponseDto>> GetById(int id)
    {
        var item = await _context.Etudiants.AsNoTracking().Where(x => x.IdEtudiant == id).Select(x => new EtudiantResponseDto
        {
            IdEtudiant = x.IdEtudiant,
            Nom = x.Nom,
            Prenom = x.Prenom,
            Email = x.Email,
        }).FirstOrDefaultAsync();
        if (item == null) return NotFound();
        return Ok(item);
    }

    [HttpPost]
    public async Task<ActionResult<EtudiantResponseDto>> Create(EtudiantCreateDto dto)
    {
        var item = new Etudiant
        {
            Nom = dto.Nom,
            Prenom = dto.Prenom,
            Email = dto.Email,
            MotDePasse = dto.MotDePasse,
        };
        _context.Etudiants.Add(item);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = item.IdEtudiant }, new EtudiantResponseDto
        {
            IdEtudiant = item.IdEtudiant,
            Nom = item.Nom,
            Prenom = item.Prenom,
            Email = item.Email,
        });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, EtudiantUpdateDto dto)
    {
        var item = await _context.Etudiants.FindAsync(id);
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
        var item = await _context.Etudiants.FindAsync(id);
        if (item == null) return NotFound();
        _context.Etudiants.Remove(item);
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