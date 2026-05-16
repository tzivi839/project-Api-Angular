using project_server.Models;

namespace project_server.DAL.interfaces
{
    public interface IRaffleDal
    {
        // שליפת הזמנות ששולמו עבור מתנה ספציפית (לצורך ביצוע ההגרלה)
        Task<List<Order>> GetPaidOrdersByGiftIdAsync(int giftId);

        // שמירת תוצאת ההגרלה בטבלה
        Task SaveRaffleResultAsync(RaffleResult result);

        // שליפת כל הזוכים (עבור דוח זוכים)
        Task<List<RaffleResult>> GetAllWinnersAsync();

        // שליפת כל ההזמנות ששולמו במערכת (עבור דוח הכנסות)
        Task<List<Order>> GetAllPaidOrdersAsync();
    }
}