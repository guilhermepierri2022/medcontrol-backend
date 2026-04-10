using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MeuCrud.Api.Data;
using MeuCrud.Api.Models;

namespace MeuCrud.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProntuariosController : ControllerBase
{
    private readonly AppDbContext _context;

    public ProntuariosController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Prontuario>>> Get()
    {
        return await _context.Prontuarios.ToListAsync();
    }

    [HttpPost]
    public async Task<ActionResult<Prontuario>> Post(Prontuario prontuario)
    {
        _context.Prontuarios.Add(prontuario);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(Get), new { id = prontuario.Id }, prontuario);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var prontuario = await _context.Prontuarios.FindAsync(id);

        if (prontuario == null)
            return NotFound();

        _context.Prontuarios.Remove(prontuario);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}