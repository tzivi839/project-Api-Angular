using System.ComponentModel.DataAnnotations;

namespace project_server.Models
{
    public class User
    {
        [Key] // מגדיר שזה ה-ID הראשי
        public int Id { get; set; }

        [Required] // חובה להזין שם
        public string Name { get; set; }

        [Required] // חובה אימייל (בשביל ה-Login)
        public string Email { get; set; }

        public string Phone { get; set; }

        [Required] // חובה סיסמה
        public string Password { get; set; }

        public string Role { get; set; } // "manager" או "customer"

        // השורה שמוסיפה את הקשר להזמנות (Navigation Property)
        public List<Order> Orders { get; set; } = new List<Order>();
    }
}