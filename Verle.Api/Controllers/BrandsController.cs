using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Verle.Api.DTO;
using Verle.Data;
using Verle.Data.Models;

namespace Verle.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class BrandsController : ControllerBase
{
    private VerleContext Context { get; set; }

    public BrandsController(VerleContext context) => Context = context;
    
    [HttpGet]
    public async Task<ActionResult<BrandDto[]>> Get() =>
        Ok(await Context.Brands.Select(x => new BrandDto
        {
            Id = x.Id,
            Name = x.Name,
            GroupId = x.GroupId,
        }).ToArrayAsync());

    [HttpGet("{id}")]
    public async Task<ActionResult<BrandDto>> Get(long id) => 
        Ok(await Context.Brands.Where(x => x.Id == id).Select(x => new BrandDto
        {
            Id = x.Id,
            Name = x.Name,
            GroupId = x.GroupId,
        }).SingleOrDefaultAsync());


    [HttpPost]
    public async Task<ActionResult<BrandDto>> Add(BrandCreateDto newBrandData)
    {
        var brand = new Brand
        {
            GroupId = newBrandData.GroupId,
            Name = newBrandData.Name,
        };

        await Context.Brands.AddAsync(brand);
        await Context.SaveChangesAsync();
        return Ok(brand);
    }

    [HttpPatch("{id}")]
    public async Task<ActionResult<BrandDto>> Update(long id, BrandUpdateDto updatedBrandData)
    {
        var brand = Context.Brands.SingleOrDefault(x => x.Id == id);

        if (brand == null)
            return NotFound();

        brand.Name = updatedBrandData.Name;
        brand.GroupId = updatedBrandData.GroupId;

        Context.Brands.Update(brand);
        await Context.SaveChangesAsync();
        return Ok(brand);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(long id)
    {
        var brand = await Context.Brands.SingleAsync(x => x.Id == id);
        if (brand == null)
            return NotFound();

        Context.Brands.Remove(brand);
        await Context.SaveChangesAsync();

        return NoContent();
    }
}
