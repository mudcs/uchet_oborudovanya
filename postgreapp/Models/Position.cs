using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace postgreapp.Models
{
    public class Position
    {
        [Key]
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        public ICollection<Employee> Employees { get; set; } = new List<Employee>();
    }
}