using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Pronia.Models
{
    public class Employe
    {
        public int Id { get; set; } 
        public string Name { get; set; }
        public string Surname { get; set; }
        public string? Message { get; set; }
        public string? Image { get; set; }
        [Required]
        public int PositionId { get; set; }
        public Positions? Position { get; set; }

        [NotMapped]
        public IFormFile? Photo { get; set; }
    }
}
