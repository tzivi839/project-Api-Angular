using project_server.Models.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace project_server.BLL.interfaces
{
    public interface IOrderBll
    {
        // שליפת כל ההזמנות עם אפשרות למיון (יקר/פופולרי)
        Task<IEnumerable<OrderDto>> GetAllOrdersAsync(string? sortBy = null);

        // שליפת הזמנה בודדת לפי ID
        Task<OrderDto> GetOrderByIdAsync(int id);

        // צפייה ברכישות עבור מתנה ספציפית (דרישת ניהול רכישות)
        Task<IEnumerable<OrderDto>> GetOrdersByGiftIdAsync(int giftId);

        // הוספת הזמנה חדשה (לסל)
        Task AddOrderAsync(OrderDto orderDto);

        // אישור רכישה סופי (מעבר מסל לתשלום)
        Task ConfirmPurchaseAsync(int userId);

        // מחיקת הזמנה (רק אם היא עדיין בסל)
        Task<bool> DeleteOrderAsync(int id);

        Task<IEnumerable<OrderDto>> GetOrdersByUserIdAsync(int userId);
    }
}