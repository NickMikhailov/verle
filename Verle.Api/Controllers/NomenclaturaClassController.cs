using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Verle.Api.DTO;
using Verle.Data;
using Verle.Data.Models;

namespace Verle.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class NomenclaturaClassController : ControllerBase
{
    private VerleContext Context { get; set; }

    public NomenclaturaClassController(VerleContext context) => Context = context;
    
    [HttpGet]
    public async Task<ActionResult<NomenclaturaClassDto[]>> Get() =>
        Ok(await Context.NomenclaturaClasses.Select(x => new NomenclaturaClassDto
        {
            Id = x.Id,
            Name = x.Name,
            ParentId = x.ParentId,
        }).ToArrayAsync());

    [HttpGet("{id}")]
    public async Task<ActionResult<NomenclaturaClassDto>> Get(long id) => 
        Ok(await Context.NomenclaturaClasses.Where(x => x.Id == id).Select(x => new NomenclaturaClassDto
        {
            Id = x.Id,
            Name = x.Name,
            ParentId = x.ParentId,
        }).SingleOrDefaultAsync());


    [HttpPost]
    public async Task<ActionResult<NomenclaturaClassDto>> Add(NomenclaturaClassDto data)
    {
        var nomenclaturaClass = new NomenclaturaClass
        {
            ParentId = data.ParentId,
            Name = data.Name,
        };

        await Context.NomenclaturaClasses.AddAsync(nomenclaturaClass);
        await Context.SaveChangesAsync();
        data.Id = nomenclaturaClass.Id;
        return Ok(data);
    }

    [HttpPatch("{id}")]
    public async Task<ActionResult<NomenclaturaClassDto>> Update(long id, NomenclaturaClassUpdateDto data)
    {
        var nc = Context.NomenclaturaClasses.SingleOrDefault(x => x.Id == id);

        if (nc == null)
            return NotFound();

        if (!string.IsNullOrEmpty(data.Name))
        {
            nc.Name = data.Name;
        }
        if (data.ParentId.HasValue)
        {
            nc.ParentId = data.ParentId.Value == 0 ? null : data.ParentId.Value;
        }

        Context.NomenclaturaClasses.Update(nc);
        await Context.SaveChangesAsync();
        return Ok(nc);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(long id)
    {
        var nomenclaturaClass = await Context.NomenclaturaClasses.SingleAsync(x => x.Id == id);
        if (nomenclaturaClass == null)
            return NotFound();

        Context.NomenclaturaClasses.Remove(nomenclaturaClass);
        await Context.SaveChangesAsync();

        return NoContent();
    }
}
