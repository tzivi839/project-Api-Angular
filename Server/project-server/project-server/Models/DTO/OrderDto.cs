namespace project_server.Models.DTO
{
    public class OrderDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int GiftId { get; set; }
        public int Quantity { get; set; }
        public int Status { get; set; }
        public DateTime OrderDate { get; set; }

        // השדות שחסרים לך וגורמים לשגיאה ב-Mapping:
        public string? UserName { get; set; }
        public string? GiftName { get; set; }
        public decimal GiftPrice { get; set; } // ודאי שהשם כתוב בדיוק כך
    }
}