using System.ComponentModel.DataAnnotations;

namespace project_server.Models
{
    public class Donor
    {
    [Key]
    public int Id { get; set; }
    [Required]
    public string Name { get; set; }
    public string Email { get; set; }

    // קשר למתנות (תורם אחד להרבה מתנות)
    public List<Gift> Gifts { get; set; } = new List<Gift>();
}
}
