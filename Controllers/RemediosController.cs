using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MeuCrud.Api.Data;
using MeuCrud.Api.Models;

namespace MeuCrud.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RemediosController : ControllerBase
{
    private readonly AppDbContext _context;

    public RemediosController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Remedio>>> Get()
    {
        return await _context.Remedios.ToListAsync();
    }

    [HttpPost]
    public async Task<ActionResult<Remedio>> Post(Remedio remedio)
    {
        _context.Remedios.Add(remedio);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(Get), new { id = remedio.Id }, remedio);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var remedio = await _context.Remedios.FindAsync(id);

        if (remedio == null)
            return NotFound();

        _context.Remedios.Remove(remedio);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}