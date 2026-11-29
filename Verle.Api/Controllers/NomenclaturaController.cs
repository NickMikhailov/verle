using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Verle.Api.DTO;
using Verle.Data;
using Verle.Data.Models;

namespace Verle.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class NomenclaturaController : ControllerBase
{
    private VerleContext _context { get; set; }

    public NomenclaturaController(VerleContext context) => this._context = context;
    
    [HttpGet]
    public async Task<ActionResult<object>> Get() =>
        Ok(await _context.Nomenclaturas.Select(x => new
        {
            x.Id,
            x.Name,
            ClassId = x.NomenclaturaClassId,
            x.BrandId,
            x.Id1C,
        }).ToArrayAsync());

    [HttpGet("{id}")]
    public async Task<ActionResult<object>> Get(long id) => 
        Ok(await _context.Nomenclaturas.Where(x => x.Id == id).Select(x => new
        {
            x.Id,
            x.Name,
            ClassId = x.NomenclaturaClassId,
            x.BrandId,
            x.Id1C,
        }).SingleOrDefaultAsync());


    [HttpPost]
    public async Task<ActionResult<object>> Add(NomenclaturaCreateDto data)
    {
        var n = new Nomenclatura
        {
            Id1C = data.Id1C,
            BrandId = data.BrandId,
            Name = data.Name,
            NomenclaturaClassId = data.ClassId,
        };

        await _context.Nomenclaturas.AddAsync(n);
        await _context.SaveChangesAsync();
        return Ok(n);
    }

    [HttpPatch("{id}")]
    public async Task<ActionResult<object>> Update(long id, NomenclaturaUpdateDto updated)
    {
        var n = _context.Nomenclaturas.SingleOrDefault(x => x.Id == id);

        if (n == null)
            return NotFound();

        if (!string.IsNullOrWhiteSpace(updated.Name))
            n.Name = updated.Name;
        if (!string.IsNullOrWhiteSpace(updated.Id1C))
            n.Id1C = updated.Id1C;
        if (updated.ClassId.HasValue)
            n.NomenclaturaClassId = updated.ClassId.Value;
        if (updated.BrandId.HasValue)
            n.BrandId = updated.BrandId.Value == 0 ? null : updated.BrandId.Value;

        _context.Nomenclaturas.Update(n);
        await _context.SaveChangesAsync();
        return Ok(n);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(long id)
    {
        var nc = await _context.Nomenclaturas.SingleAsync(x => x.Id == id);
        if (nc == null)
            return NotFound();

        _context.Nomenclaturas.Remove(nc);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
