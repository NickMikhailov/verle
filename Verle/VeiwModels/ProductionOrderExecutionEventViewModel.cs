using System;

namespace Verle.ViewModels
{
    public class ProductionOrderExecutionEventViewModel
    {
        public long Id { get; set; }

        public DateTime OccurredAt { get; set; }

        public long ExecutionStatusId { get; set; }

        public string StatusName { get; set; } = string.Empty;

        public string? Comment { get; set; }
    }
}