using System.ComponentModel.DataAnnotations;

namespace EMSFactoryDashboard_CSR.Api.Models
{
    public class EMSFactDashboardMachine
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string MachineName { get; set; } = string.Empty;

        [Required, MaxLength(50)]
        public string LineNumber { get; set; } = string.Empty;

        [Required, MaxLength(20)]
        public string Status { get; set; } = "Idle"; // Running | Idle | Fault

        [MaxLength(100)]
        public string MachineType { get; set; } = string.Empty;

        public DateTime LastUpdated { get; set; } = DateTime.Now;

        // Navigation
        public ICollection<EMSFactDashboardProductionLog> ProductionLogs { get; set; } = new List<EMSFactDashboardProductionLog>();
    }
}
