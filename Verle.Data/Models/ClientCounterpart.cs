using Microsoft.EntityFrameworkCore;
using Verle.Data.Models;

namespace Verle.Data.Models;

[PrimaryKey(nameof(ClientId), nameof(CounterpartId))]
[Index(nameof(CounterpartId))]
public class ClientCounterpart
{
    public long ClientId { get; set; }
    public Client Client { get; set; } = null!;
    public long CounterpartId { get; set; }
    public Counterpart Counterpart { get; set; } = null!;
}
