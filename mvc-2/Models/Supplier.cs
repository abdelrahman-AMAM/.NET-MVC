using System.ComponentModel.DataAnnotations;

namespace mvc_2.Models
{
    public class Supplier
    {
        public int SupplierId { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; }

        [EmailAddress]
        public string ContactEmail { get; set; }

        public string? Location { get; set; } 

        public ICollection<Product> Products { get; set; }
    }

}
