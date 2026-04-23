using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EMSFactoryDashboard_CSR.Api.Models
{
    public class EMSFactDashboardProductionLog
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey("Machine")]
        public int MachineId { get; set; }

        public DateTime ShiftDate { get; set; } = DateTime.Today;

        [Required, MaxLength(20)]
        public string ShiftName { get; set; } = "Morning"; // Morning | Afternoon | Night

        public int UnitsProduced { get; set; } = 0;

        public int TargetUnits { get; set; } = 0;

        public int DefectCount { get; set; } = 0;

        public int PassCount { get; set; } = 0;

        public DateTime RecordedAt { get; set; } = DateTime.Now;

        // Navigation
        public EMSFactDashboardMachine Machine { get; set; } = null!;
    }
}
