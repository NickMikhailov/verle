using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Verle.Api.DTO;
using Verle.Data;
using Verle.Data.Models;

namespace Verle.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class SalesChannelController : ControllerBase
{
    private VerleContext Context { get; set; }

    public SalesChannelController(VerleContext context) => Context = context;
    
    [HttpGet]
    public async Task<ActionResult<NomenclaturaClassDto[]>> Get() =>
        Ok(await Context.SalesChannels.Select(x => new NomenclaturaClassDto
        {
            Id = x.Id,
            Name = x.Name,
            ParentId = x.ParentId,
        }).ToArrayAsync());

    [HttpGet("{id}")]
    public async Task<ActionResult<NomenclaturaClassDto>> Get(long id) => 
        Ok(await Context.SalesChannels.Where(x => x.Id == id).Select(x => new NomenclaturaClassDto
        {
            Id = x.Id,
            Name = x.Name,
            ParentId = x.ParentId,
        }).SingleOrDefaultAsync());


    [HttpPost]
    public async Task<ActionResult<NomenclaturaClassDto>> Add(NomenclaturaClassDto data)
    {
        var sc = new SalesChannel
        {
            ParentId = data.ParentId,
            Name = data.Name,
        };

        await Context.SalesChannels.AddAsync(sc);
        await Context.SaveChangesAsync();
        data.Id = sc.Id;
        return Ok(data);
    }

    [HttpPatch("{id}")]
    public async Task<ActionResult<NomenclaturaClassDto>> Update(long id, NomenclaturaClassUpdateDto data)
    {
        var sc = Context.SalesChannels.SingleOrDefault(x => x.Id == id);

        if (sc == null)
            return NotFound();

        if (!string.IsNullOrEmpty(data.Name))
        {
            sc.Name = data.Name;
        }
        if (data.ParentId.HasValue)
        {
            sc.ParentId = data.ParentId.Value == 0 ? null : data.ParentId.Value;
        }

        Context.SalesChannels.Update(sc);
        await Context.SaveChangesAsync();
        return Ok(sc);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(long id)
    {
        var sc = await Context.SalesChannels.SingleAsync(x => x.Id == id);
        if (sc == null)
            return NotFound();

        Context.SalesChannels.Remove(sc);
        await Context.SaveChangesAsync();

        return NoContent();
    }
}
