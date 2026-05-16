using project_server.Models.DTO;

namespace project_server.BLL.interfaces
{
    public interface IRaffleBll
    {
        // מבצע הגרלה למתנה ספציפית ומחזיר את פרטי הזוכה כ-DTO
        Task<RaffleResultDto?> RunRaffleAsync(int giftId);

        // מחזיר דוח של כל הזוכים מה-DB
        Task<List<RaffleResultDto>> GetWinnersReportAsync();

        // מחזיר דוח הכנסות מחושב
        Task<IncomeReportDto> GetIncomeReportAsync();
        Task<List<GiftDto>> GetGiftsStatusForManagerAsync();
    }
}