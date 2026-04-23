namespace EMSFactoryDashboard_CSR.Models
{
    public class MachineDto
    {
        public int Id { get; set; }
        public string MachineName { get; set; } = string.Empty;
        public string LineNumber { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string MachineType { get; set; } = string.Empty;
        public DateTime LastUpdated { get; set; }
    }

    public class ProductionLogDto
    {
        public int Id { get; set; }
        public int MachineId { get; set; }
        public string MachineName { get; set; } = string.Empty;
        public DateTime ShiftDate { get; set; }
        public string ShiftName { get; set; } = string.Empty;
        public int UnitsProduced { get; set; }
        public int TargetUnits { get; set; }
        public int DefectCount { get; set; }
        public int PassCount { get; set; }
        public DateTime RecordedAt { get; set; }
    }

    public class InventoryItemDto
    {
        public int Id { get; set; }
        public string ComponentName { get; set; } = string.Empty;
        public string PartNumber { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public int StockLevel { get; set; }
        public int MinimumStock { get; set; }
        public int MaximumStock { get; set; }
        public string Unit { get; set; } = string.Empty;
        public DateTime LastUpdated { get; set; }

        public bool IsLowStock => StockLevel <= MinimumStock;
        public string StockStatus => StockLevel == 0 ? "Out of Stock"
            : StockLevel <= MinimumStock ? "Low Stock"
            : "In Stock";
    }

    public class AlertLogDto
    {
        public int Id { get; set; }
        public int? MachineId { get; set; }
        public string Severity { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public string Source { get; set; } = string.Empty;
        public bool IsResolved { get; set; }
        public DateTime TriggeredAt { get; set; }
        public DateTime? ResolvedAt { get; set; }
    }
}
