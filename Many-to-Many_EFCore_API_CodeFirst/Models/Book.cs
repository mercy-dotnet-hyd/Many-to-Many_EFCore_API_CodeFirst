using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Many_to_Many_EFCore_API_CodeFirst.Models
{
    [Table("Books")]
    public class Book
    {
        [Key]
        public int BookId { get; set; }

        [Required]
        [MaxLength(200)]
        public string Title { get; set; }

        [Required]
        public decimal Price { get; set; }

        // Navigation property
        public ICollection<BookOrder> Orders { get; set; } = new List<BookOrder>();
    }
}
