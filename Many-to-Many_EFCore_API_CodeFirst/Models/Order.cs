using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Many_to_Many_EFCore_API_CodeFirst.Models
{
    [Table("Orders")]
    public class Order
    {
        [Key]
        public int OrderId { get; set; }

        [Required]
        [MaxLength(200)]
        public string CustomerName { get; set; }

        [Required]
        public DateTime OrderDate { get; set; }

        // Navigation property
        public ICollection<BookOrder> Books { get; set; } = new List<BookOrder>();
    }
}
