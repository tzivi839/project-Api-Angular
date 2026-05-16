using project_server.Models.DTO;

namespace project_server.BLL.interfaces
{
    public interface IDonorBll
    {
        Task<IEnumerable<DonorDto>> GetAllDonorsAsync(string? name = null, string? email = null, string? giftName = null);
        Task<DonorDto?> GetDonorByIdAsync(int id);
        Task AddDonorAsync(DonorDto donorDto);
        Task UpdateDonorAsync(int id, DonorDto donorDto);
        Task DeleteDonorAsync(int id);
    }
}