using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Verle.Data.Models;

namespace Verle.Api.DTO;

public class BrandDto
{
    public long Id { get; set; }

    public required string Name { get; set; }

    public required long GroupId { get; set; }
}