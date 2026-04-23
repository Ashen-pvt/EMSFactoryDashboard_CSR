using EMSFactoryDashboard_CSR.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace EMSFactoryDashboard_CSR.Api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<EMSFactDashboardMachine> EMSFactDashboardMachines { get; set; }
        public DbSet<EMSFactDashboardProductionLog> EMSFactDashboardProductionLogs { get; set; }
        public DbSet<EMSFactDashboardInventoryItem> EMSFactDashboardInventoryItems { get; set; }
        public DbSet<EMSFactDashboardAlertLog> EMSFactDashboardAlertLogs { get; set; }
    }
}
