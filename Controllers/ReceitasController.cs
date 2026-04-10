using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MeuCrud.Api.Data;
using MeuCrud.Api.Models;

namespace MeuCrud.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReceitasController : ControllerBase
{
    private readonly AppDbContext _context;

    public ReceitasController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Receita>>> Get()
    {
        return await _context.Receitas.ToListAsync();
    }

    [HttpPost]
    public async Task<ActionResult<Receita>> Post(Receita receita)
    {
        _context.Receitas.Add(receita);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(Get), new { id = receita.Id }, receita);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var receita = await _context.Receitas.FindAsync(id);

        if (receita == null)
            return NotFound();

        _context.Receitas.Remove(receita);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}