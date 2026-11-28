namespace Verle.Models;

public class Client
{
    public long Id { get; set; }
    public required Counterpart Counterpart { get; set; }
    public long ClientGroupId { get; set; }
    public required ClientGroup ClientGroup { get; set; }
    public SalesChannel? SalesChannel { get; set; }
    public long? SalesChannelId { get; set; }
}
