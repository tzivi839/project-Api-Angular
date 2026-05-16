using project_server.Models;

namespace project_server.DAL.Interfaces
{
    public interface IOrderDal
    {
        Task<IEnumerable<Order>> GetAllAsync(); // שליפת כל הרשימה
        Task AddAsync(Order order);            // הוספה ל-DB
        Task UpdateRangeAsync(IEnumerable<Order> orders); // עדכון סטטוס לקבוצה
        Task DeleteAsync(int id);              // מחיקה פיזית מה-DB

        Task<Order> GetByIdAsync(int id);//שליפה לפי ID מסוים 

        Task<IEnumerable<Order>> GetByUserIdAsync(int userId);
    }
}