using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EMSFactoryDashboard_CSR.Api.Models
{
    public class EMSFactDashboardAlertLog
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey("Machine")]
        public int? MachineId { get; set; }

        [Required, MaxLength(20)]
        public string Severity { get; set; } = "Info"; // Info | Warning | Critical

        [Required, MaxLength(255)]
        public string Message { get; set; } = string.Empty;

        [MaxLength(100)]
        public string Source { get; set; } = string.Empty;

        public bool IsResolved { get; set; } = false;

        public DateTime TriggeredAt { get; set; } = DateTime.Now;

        public DateTime? ResolvedAt { get; set; }

        // Navigation
        public EMSFactDashboardMachine? Machine { get; set; }
    }
}
