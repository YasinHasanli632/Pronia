

using System.ComponentModel.DataAnnotations;

namespace Pronia.Models
{
    public class Category
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Duzgun yaz bos qoyma")]
        [MaxLength(25, ErrorMessage = "25 den yuxari ola bilmez")]
        public string Name { get; set; }

       
        public List<Product>? Products { get; set; }

        
    }
}
