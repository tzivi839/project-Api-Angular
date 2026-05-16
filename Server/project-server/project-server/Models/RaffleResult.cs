using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace project_server.Models
{
    public class RaffleResult
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey(nameof(Gift))]
        public int GiftId { get; set; }
        public Gift Gift { get; set; }
       
        [ForeignKey(nameof(User))]

        public int WinnerUserId { get; set; }
        public User WinnerUser { get; set; }

        public DateTime RaffleDate { get; set; }
    }
}
