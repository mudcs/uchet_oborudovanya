using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace postgreapp.Models
{
    [Index(nameof(Name), nameof(SerialNumber), IsUnique = true)]
    public class Equipment
    {
        [Key]
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        public string SerialNumber { get; set; } = null!;

        public DateTime purchase_date { get; set; }

        public int warranty_period { get; set; }

        public DateTime last_maintenance_date { get; set; }

        public DateTime next_maintenance_date { get; set; }

        [Display(Name = "Статус")]
        public int StatusId { get; set; }

        [ForeignKey("StatusId")]
        public Status? Status { get; set; }

        public DateTime replacement_date { get; set; }

        public string replacement_reason { get; set; } = null!;

        public int LocationId { get; set; }

        [ForeignKey("LocationId")]
        public Location? Location { get; set; }

        public int CategoryId { get; set; }

        [ForeignKey("CategoryId")]
        public Category? Category { get; set; }

        [Display(Name = "Ответственный сотрудник")]
        public int? EmployeeId { get; set; }

        [ForeignKey("EmployeeId")]
        public Employee? Employee { get; set; }

        public int? ManufacturerId { get; set; }

        [ForeignKey("ManufacturerId")]
        public Manufacturer? Manufacturer { get; set; }

        public ICollection<MaintenanceRecord> MaintenanceRecords { get; set; } = new List<MaintenanceRecord>();

    }
}