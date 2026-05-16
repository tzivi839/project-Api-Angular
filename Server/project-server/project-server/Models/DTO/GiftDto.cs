namespace project_server.Models.DTO
{
    public class GiftDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int DonorId { get; set; }
        public string? DonorName { get; set; } // אופציונלי - מגיע מהמיפוי
        public string? Category { get; set; }
        public int PurchasersCount { get; set; } // מחושב אוטומטית
        public bool IsDrawn { get; set; } // האם המתנה כבר הוגרלה? (חדש)
        public int? WinnerId { get; set; } // מזהה המשתמש שזכה (חדש)
        public string? WinnerName { get; set; } // שם הזוכה לתצוגה באנגולר (חדש)
    }
}