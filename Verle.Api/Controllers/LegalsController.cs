using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Verle.Api.DTO;
using Verle.Data;
using Verle.Data.Models;

namespace Verle.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class LegalsController : ControllerBase
{
    private VerleContext Context { get; set; }

    public LegalsController(VerleContext context) => Context = context;
    
    [HttpGet]
    public async Task<ActionResult<object[]>> Get() =>
        Ok(await Context.Legals.Include(x => x.Counterpart).AsNoTracking().Select(x => new
        {
            x.Id,
            x.FullName,
            x.ShortName,
            x.Counterpart.INN,
            x.Id1C,
        }).ToArrayAsync());

    [HttpGet("{id}")]
    public async Task<ActionResult<object>> Get([FromRoute] long id)
    {
        var l = await Context.Legals
            .Include(x => x.Counterpart)
            .AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => new
            {
                x.Id,
                x.FullName,
                x.ShortName,
                x.Counterpart.INN,
                x.Id1C,
            }).SingleOrDefaultAsync();
        
        if (l == null)
            return NotFound();
        
        return Ok(l);
    }


    [HttpPost]
    public async Task<ActionResult<object>> Add(CreateLegalDto data)
    {
        var c = new Counterpart
        {
            INN = data.INN,
        };
        await Context.Counterparts.AddAsync(c);

        var l = new Legal
        {
            Counterpart = c,
            FullName = data.FullName,
            ShortName = data.ShortName,
            Id1C = data.Id1C,
        };
        await Context.Legals.AddAsync(l);

        await Context.SaveChangesAsync();
        
        return await Get(c.Id);
    }

    [HttpPatch("{id}")]
    public async Task<ActionResult<object>> Update([FromRoute] long id, LegalUpdateDto data)
    {
        var original = await Context.Legals.Include(x => x.Counterpart).Where(x => x.Id == id).SingleOrDefaultAsync() ;

        if (original == null)
            return NotFound();

        Legal l = original;
        Counterpart c = l.Counterpart;

        if (!string.IsNullOrEmpty(data.ShortName))
            l.ShortName = data.ShortName;

        if (!string.IsNullOrEmpty(data.FullName))
            l.FullName = data.FullName;

        if (!string.IsNullOrEmpty(data.Id1C))
            l.Id1C = data.Id1C;

        
        if (!string.IsNullOrEmpty(data.INN))
            c.INN = data.INN;

        Context.Legals.Update(l);
        Context.Counterparts.Update(c);

        await Context.SaveChangesAsync();

        return await Get(id);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete([FromRoute] long id)
    {
        var c = await Context.Counterparts.SingleAsync(x => x.Id == id);
        if (c == null)
            return NotFound();

        Context.Counterparts.Remove(c);

        await Context.SaveChangesAsync();

        return NoContent();
    }
}
