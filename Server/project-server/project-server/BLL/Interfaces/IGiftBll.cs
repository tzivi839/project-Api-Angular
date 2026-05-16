using project_server.Models.DTO;

namespace project_server.BLL.interfaces
{
    public interface IGiftBll
    {
        Task<IEnumerable<GiftDto>> GetAllGiftsAsync(string? name = null, string? donorName = null, int? minPurchasers = null);
        Task<GiftDto> GetGiftByIdAsync(int id);
        Task AddGiftAsync(GiftDto giftDto);
        Task UpdateGiftAsync(GiftDto giftDto);
        Task DeleteGiftAsync(int id);
    }
}