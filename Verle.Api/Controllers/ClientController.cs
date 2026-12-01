using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Verle.Api.DTO;
using Verle.Data;
using Verle.Data.Models;

namespace Verle.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class ClientsController : ControllerBase
{
    private VerleContext Context { get; set; }

    public ClientsController(VerleContext context) => Context = context;
    
    [HttpGet]
    public async Task<ActionResult<object[]>> Get()
    {
        var data = await
            (from c in Context.Clients
             join cc in Context.ClientCounterparts on c.Id equals cc.ClientId
             join sc in Context.SalesChannels on c.SalesChannelId equals sc.Id into scn
             from sc in scn.DefaultIfEmpty()
             select new
             {
                 c.Id,
                 c.Name,
                 c.SalesChannelId,
                 cc.CounterpartId,
                 SalesChannelName = sc.Name,
             }).ToArrayAsync();

        return Ok(data.GroupBy(x => new {
            x.Id,
            x.Name,
            x.SalesChannelId,
            x.SalesChannelName,
        }).Select(x => new
        {
            x.Key.Id,
            x.Key.Name,
            x.Key.SalesChannelId,
            x.Key.SalesChannelName,
            LegalIds = data.Select(y => y.CounterpartId).ToArray()
        }).ToArray());
    }   

    [HttpGet("{id}")]
    public async Task<ActionResult<object>> Get([FromRoute] long id)
    {
        var data = await
            (from c in Context.Clients
             join cc in Context.ClientCounterparts on c.Id equals cc.ClientId
             join sc in Context.SalesChannels on c.SalesChannelId equals sc.Id into scn
             from sc in scn.DefaultIfEmpty()
             where c.Id == id
             select new
             {
                 c.Id,
                 c.Name,
                 c.SalesChannelId,
                 cc.CounterpartId,
                 SalesChannelName = sc.Name,
             }).ToArrayAsync();

        if (data.Length == 0)
            return NotFound();

        return Ok(data.GroupBy(x => new {
            x.Id,
            x.Name,
            x.SalesChannelId,
            x.SalesChannelName,
        }).Select(x => new
        {
            x.Key.Id,
            x.Key.Name,
            x.Key.SalesChannelId,
            x.Key.SalesChannelName,
            LegalIds = data.Select(y => y.CounterpartId).ToArray()
        }).Single());
    }

    /*
    [HttpPost]
    public async Task<ActionResult<object>> Add(CreateClientDto data)
    {
        var c = new Counterpart
        {
            INN = data.INN,
        };
        await Context.Counterparts.AddAsync(c);

        var l = new Client
        {
            Counterpart = c,
            FullName = data.FullName,
            ShortName = data.ShortName,
            Id1C = data.Id1C,
        };
        await Context.Clients.AddAsync(l);

        await Context.SaveChangesAsync();
        
        return await Get(c.Id);
    }*/

    [HttpPatch("{id}")]
    public async Task<ActionResult<object>> Update([FromRoute] long id, ClientUpdateDto data)
    {
        var original = await Context.Clients.Where(x => x.Id == id).SingleOrDefaultAsync() ;

        if (original == null)
            return NotFound();

        Client c = original;

        if (!string.IsNullOrEmpty(data.Name))
            c.Name = data.Name;

        if (data.SalesChannelId.HasValue)
            c.SalesChannelId = data.SalesChannelId.Value;

        if (data.LegalData != null)
        {
            var lc = new LegalsController(Context);
            await lc.Update(data.LegalData.Id, data.LegalData);
        }

        await Context.SaveChangesAsync();

        return await Get(id);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete([FromRoute] long id)
    {
        var c = await Context.Clients.SingleAsync(x => x.Id == id);
        if (c == null)
            return NotFound();

        Context.Clients.Remove(c);

        await Context.SaveChangesAsync();

        return NoContent();
    }
}
