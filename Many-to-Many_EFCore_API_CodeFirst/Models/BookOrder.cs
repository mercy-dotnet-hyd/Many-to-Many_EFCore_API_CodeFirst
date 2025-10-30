using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Many_to_Many_EFCore_API_CodeFirst.Models
{
    [Table("BookOrders")]
    [PrimaryKey(nameof(BookId), nameof(OrderId))] // ✅ Composite PK defined here
    public class BookOrder
    {
        [ForeignKey(nameof(Book))]
        public int BookId { get; set; }

        [ForeignKey(nameof(Order))]
        public int OrderId { get; set; }

        [Required]
        public int Quantity { get; set; }

        // Navigation properties
        public Book Book { get; set; }
        public Order Order { get; set; }
    }
}
