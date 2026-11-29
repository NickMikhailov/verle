using Microsoft.EntityFrameworkCore;

namespace Verle.Data.Models;

[Index(nameof(Name), IsUnique = true)]
public class Client
{
    public long Id { get; set; }
    public required string Name { get; set; }
    public long? SalesChannelId { get; set; }
    public SalesChannel? SalesChannel { get; set; }
}
