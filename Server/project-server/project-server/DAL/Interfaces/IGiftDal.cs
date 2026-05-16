using project_server.Models;

namespace project_server.DAL.Interfaces
{
    public interface IGiftDal
    {
        Task<IEnumerable<Gift>> GetAllAsync(); // שליפת כל המתנות
        Task<Gift> GetByIdAsync(int id);      // שליפת מתנה לפי ID
        Task AddAsync(Gift gift);             // הוספת מתנה חדשה
        Task UpdateAsync(Gift gift);          // עדכון פרטי מתנה
        Task DeleteAsync(int id);             // מחיקת מתנה
    }
}