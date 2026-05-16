using System.ComponentModel.DataAnnotations;

namespace project_server.Models
{
    public class Log
    {
        [Key]
        public int Id { get; set; }

        public DateTime Timestamp { get; set; } = DateTime.Now;

        [Required]
        public string Message { get; set; }

        public string? Level { get; set; } // למשל: "Info", "Error", "Warning"

        public string? Exception { get; set; } // במקרה של שגיאת מערכת
    }
}
