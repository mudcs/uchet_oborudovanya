using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace postgreapp.Models
{
    public class Assignment
    {
        public int Id { get; set; }

       
        public int? EmployeeId { get; set; }

        [ForeignKey("EmployeeId")]
        public Employee? Employee { get; set; } 


        public int? EquipmentId { get; set; }

        [ForeignKey("EquipmentId")]
        public Equipment? Equipment { get; set; } 

        public DateTime AssignmentDate { get; set; }

        public DateTime? ReturnDate { get; set; }
                
      
       
    }

}
