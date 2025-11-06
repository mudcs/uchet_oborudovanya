using Microsoft.EntityFrameworkCore;
using postgreapp.Models;

namespace postgreapp.Context
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) 
            : base(options) 
        { 
        
        }

        public DbSet<Employee> Employees { get; set; }
        public DbSet<postgreapp.Models.Position> Positions { get; set; } = default!;
        public DbSet<postgreapp.Models.Equipment> Equipment { get; set; } = default!;
        public DbSet<postgreapp.Models.Status> Status { get; set; } = default!;
        public DbSet<postgreapp.Models.Location> Location { get; set; } = default!;
        public DbSet<postgreapp.Models.Category> Category { get; set; } = default!;
        public DbSet<postgreapp.Models.Manufacturer> Manufacturer { get; set; } = default!;
        public DbSet<postgreapp.Models.MaintenanceRecord> MaintenanceRecord { get; set; } = default!;
        public DbSet<postgreapp.Models.Assignment> Assignment { get; set; } = default!;
    }
}
