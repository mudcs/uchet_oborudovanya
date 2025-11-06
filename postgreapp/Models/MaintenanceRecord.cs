using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace postgreapp.Models
{
    public class MaintenanceRecord
    {
        [Key]
        public int Id { get; set; }

        public int EquipmentId { get; set; }

        [ForeignKey("EquipmentId")]
        public Equipment? Equipment { get; set; } = null!;

        public DateTime MaintenanceDate { get; set; }

        public string Description { get; set; } = null!;

        public int EmployeeId { get; set; }

        [ForeignKey("EmployeeId")]
        public Employee? Employee { get; set; } = null!;
    }
}
   