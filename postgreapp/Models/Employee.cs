using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace postgreapp.Models
{
    public class Employee
    {
        [Key]
        public int Id { get; set; }

        public string FirstName { get; set; } = null!;

        public string MiddleName { get; set; } = null!;
                
        public string LastName { get; set; } = null!;

        public string FullName => $"{FirstName} {MiddleName} {LastName}";


        [Display(Name = "Должность")]
        
        public int PositionId { get; set; }

        [ForeignKey("PositionId")]
        public Position? Position { get; set; } = null!;
    }
}