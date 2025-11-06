using System.ComponentModel.DataAnnotations;

namespace postgreapp.Models
{
    public class Manufacturer
    {
        [Key]
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        public string Country { get; set; } = null!;  
    }
}
