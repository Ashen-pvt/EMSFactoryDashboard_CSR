using System.ComponentModel.DataAnnotations;

namespace EMSFactoryDashboard_CSR.Api.Models
{
    public class EMSFactDashboardInventoryItem
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(150)]
        public string ComponentName { get; set; } = string.Empty;

        [MaxLength(50)]
        public string PartNumber { get; set; } = string.Empty;

        [MaxLength(50)]
        public string Category { get; set; } = string.Empty; // PCB | IC | Resistor | Connector | etc.

        public int StockLevel { get; set; } = 0;

        public int MinimumStock { get; set; } = 0;

        public int MaximumStock { get; set; } = 1000;

        [MaxLength(20)]
        public string Unit { get; set; } = "pcs";

        public DateTime LastUpdated { get; set; } = DateTime.Now;

        // Computed helper (not mapped)
        [System.ComponentModel.DataAnnotations.Schema.NotMapped]
        public bool IsLowStock => StockLevel <= MinimumStock;

        [System.ComponentModel.DataAnnotations.Schema.NotMapped]
        public string StockStatus => StockLevel == 0 ? "Out of Stock"
            : StockLevel <= MinimumStock ? "Low Stock"
            : "In Stock";
    }
}
