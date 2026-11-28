namespace Verle.Api.DTO;

public class NomenclaturaCreateDto
{
    public required string Name { get; set; }
    public long ClassId { get; set; }
    public long? BrandId { get; set; }
    public required string Id1C { get; set; }
}
