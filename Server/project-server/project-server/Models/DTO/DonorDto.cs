namespace project_server.Models.DTO
{
    public class DonorDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string? Email { get; set; }
        // כאן אפשר להוסיף רשימת שמות המתנות שהוא תרם אם תרצי
        public List<string>? GiftNames { get; set; }
    }
}