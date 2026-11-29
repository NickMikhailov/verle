using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Verle.Api.DTO;
using Verle.Data;
using Verle.Data.Models;

namespace Verle.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class BrandGroupsController : ControllerBase
{
    private VerleContext Context { get; set; }

    public BrandGroupsController(VerleContext context) => Context = context;
    
    [HttpGet]
    public async Task<ActionResult<BrandGroup[]>> Get() =>
        Ok(await Context.BrandGroups.ToArrayAsync());

    [HttpGet("id")]
    public async Task<ActionResult<BrandGroup>> Get(long id) => 
        Ok(await Context.Brands.SingleOrDefaultAsync(x => x.Id == id));


    [HttpPost]
    public async Task<ActionResult<long>> Add(BrandGroupCreateDto newBrandGroupData)
    {
        var brandGroup = new BrandGroup
        {
            Name = newBrandGroupData.Name,
        };

        await Context.BrandGroups.AddAsync(brandGroup);
        await Context.SaveChangesAsync();
        return Ok(brandGroup.Id);
    }

    [HttpDelete]
    public async Task<ActionResult> Delete(long id)
    {
        var brandGroup = await Context.BrandGroups.SingleAsync(x => x.Id == id);
        if (brandGroup == null)
            return NotFound();

        Context.BrandGroups.Remove(brandGroup);
        await Context.SaveChangesAsync();

        return NoContent();
    }
}
