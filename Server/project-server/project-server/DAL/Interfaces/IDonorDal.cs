using project_server.Models;

namespace project_server.DAL.Interfaces
{
    public interface IDonorDal
    {
        Task<IEnumerable<Donor>> GetAllAsync();
        Task<Donor?> GetByIdAsync(int id);
        Task AddAsync(Donor donor);
        Task UpdateAsync(Donor donor);
        Task DeleteAsync(int id);
    }
}
