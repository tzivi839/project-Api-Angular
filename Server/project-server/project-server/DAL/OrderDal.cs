using Microsoft.EntityFrameworkCore;
using project_server.DAL.Contexts;
using project_server.DAL.Interfaces;
using project_server.Models;

namespace project_server.DAL
{
    public class OrderDal : IOrderDal
    {
        private readonly AppDbContext _context;

        public OrderDal(AppDbContext context)
        {
            _context = context;
        }
        /// <summary>
        /// פונקציה ששולפת את כל ההזמנות
        /// </summary>
        /// <returns></returns>
        public async Task<IEnumerable<Order>> GetAllAsync()
        {
            // Include מוודא שנקבל גם את פרטי המשתמש והמתנה ולא רק ID
            return await _context.Orders
                .Include(o => o.User)
                .Include(o => o.Gift)
                .ToListAsync();
        }
        /// <summary>
        /// שליפת הזמנה ספציפית לפי קוד מזהה
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<Order> GetByIdAsync(int id)
        {
            return await _context.Orders
                .Include(o => o.User)
                .Include(o => o.Gift)
                .FirstOrDefaultAsync(o => o.Id == id);
        }
        /// <summary>
        /// פונקציה שמוסיפה רכישה
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        public async Task AddAsync(Order order)
        {
            await _context.Orders.AddAsync(order);
            await _context.SaveChangesAsync();
        }
        /// <summary>
        /// עדכון רכישה
        /// </summary>
        /// <param name="orders"></param>
        /// <returns></returns>
        public async Task UpdateRangeAsync(IEnumerable<Order> orders)
        {
            _context.Orders.UpdateRange(orders);
            await _context.SaveChangesAsync();
        }
        /// <summary>
        /// מחיקת רכישה 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task DeleteAsync(int id)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order != null)
            {
                _context.Orders.Remove(order);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<Order>> GetByUserIdAsync(int userId)
        {
            // מחזיר את כל ההזמנות של המשתמש שעדיין לא שולמו (סטטוס false)
            return await _context.Orders
                .Where(o => o.UserId == userId && o.Status == 0)
                .Include(o => o.Gift) // חשוב! כדי שנוכל לראות את פרטי המתנה בסל
                .ToListAsync();
        }
    }
}