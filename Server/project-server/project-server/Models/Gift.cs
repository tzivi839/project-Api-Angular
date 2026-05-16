using project_server.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Gift
{
    [Key]
    public int Id { get; set; }
    public string Name { get; set; }

    [Required]
    public string Category { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal TicketPrice { get; set; }

    public int DonorId { get; set; }
    public Donor? Donor { get; set; }
    public bool IsDrawn { get; set; } = false; // האם בוצעה הגרלה? ברירת מחדל: לא
    public int? WinnerId { get; set; } // ID של המשתמש שזכה. סימן השאלה אומר שזה יכול להיות Null
    // זה ה"גשר" שחסר לנו! (Navigation Property)
    [ForeignKey("WinnerId")]
    public virtual User? WinnerUser { get; set; } // <--- תוסיפי את זה
    // רשימת ההזמנות (הכרטיסים) שנקנו למתנה זו

    public List<Order> Orders { get; set; } = new List<Order>();
}