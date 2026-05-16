using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using project_server.Models;

namespace project_server.Models
{
    public class Order
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey(nameof(User))]
        public int UserId { get; set; }
        public User User { get; set; }

        [ForeignKey(nameof(Gift))]
        public int GiftId { get; set; }
        public Gift Gift { get; set; }

        [Required]
        public int Quantity { get; set; }

        [Required]
        public OrderStatus Status { get; set; }

        public DateTime OrderDate { get; set; } = DateTime.Now;
    }

    public enum OrderStatus
    {
        Draft = 0,
        Paid = 1,
        Cancelled = 2
    }
}