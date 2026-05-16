using System.ComponentModel.DataAnnotations;

namespace project_server.Models.DTO
{
    public class UserDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "חובה להזין שם")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "שם חייב להיות בין 2 ל-50 תווים")]
        public string Name { get; set; }

        [Required(ErrorMessage = "חובה להזין כתובת אימייל")]
        [EmailAddress(ErrorMessage = "פורמט האימייל אינו תקין (חסר @ או נקודה)")]
        public string Email { get; set; }

        [Required(ErrorMessage = "חובה להזין מספר טלפון")]
        [RegularExpression(@"^0\d{8,9}$", ErrorMessage = "מספר טלפון חייב להתחיל ב-0 ולהכיל 9 או 10 ספרות")]
        public string Phone { get; set; }

        public string Token { get; set; }

        public string? Role { get; set; }



    }
}