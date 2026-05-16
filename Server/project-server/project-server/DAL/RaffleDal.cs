using Microsoft.EntityFrameworkCore;
using project_server.DAL.Contexts;
using project_server.DAL.interfaces;
using project_server.Models;

namespace project_server.DAL
{
    public class RaffleDal : IRaffleDal
    {
        private readonly AppDbContext _context;

        public RaffleDal(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Order>> GetPaidOrdersByGiftIdAsync(int giftId)
        {
            return await _context.Orders
                .Include(o => o.User)
                .Include(o => o.Gift)
                // המרה ל-int כדי לאפשר השוואה לסטטוס 1 (Paid)
                .Where(o => o.GiftId == giftId && (int)o.Status == 1)
                .ToListAsync();
        }

        public async Task SaveRaffleResultAsync(RaffleResult result)
        {
            // 1. בדיקה שלא הוגרל כבר זוכה למתנה הזו בטבלת התוצאות
            var exists = await _context.RaffleResults.AnyAsync(r => r.GiftId == result.GiftId);

            if (!exists)
            {
                // 2. שמירת תוצאת ההגרלה בטבלת התוצאות
                await _context.RaffleResults.AddAsync(result);

                // 3. עדכון המתנה עצמה כ"הוגרלה" (זה מה שחוסם את הרכישה!)
                var gift = await _context.Gifts.FindAsync(result.GiftId);
                if (gift != null)
                {
                    gift.IsDrawn = true; // סימון שהמתנה סגורה לרכישה
                    gift.WinnerId = result.WinnerUserId; // רישום ה-ID של הזוכה בתוך טבלת המתנות
                    _context.Gifts.Update(gift);
                }

                // 4. שמירת כל השינויים בבת אחת (Atomic Operation)
                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<RaffleResult>> GetAllWinnersAsync()
        {
            return await _context.RaffleResults
                .Include(r => r.Gift)
                .Include(r => r.WinnerUser)
                .ToListAsync();
        }

        public async Task<List<Order>> GetAllPaidOrdersAsync()
        {
            return await _context.Orders
                .Include(o => o.Gift)
                // המרה ל-int כדי לסכם את כל ההזמנות ששולמו
                .Where(o => (int)o.Status == 1)
                .ToListAsync();
        }
    }
}