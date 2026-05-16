using Microsoft.EntityFrameworkCore; // השורה הכי חשובה! היא תעלים את האדום מ-ToListAsync ו-FirstOrDefaultAsync
using project_server.DAL.Contexts;
using project_server.DAL.Interfaces;
using project_server.Models;

namespace project_server.DAL
{
    public class UserDal:IUserDal
    {
        private readonly AppDbContext _context;

        // ה-Constructor שמקבל את הקשר ל-DB
        public UserDal(AppDbContext context)
        {
            _context = context;
        }

        // שליפת כל המשתמשים
        public async Task<IEnumerable<User>> GetAllUsersAsync()
        {
            return await _context.Users.ToListAsync();
        }

        // שליפת משתמש לפי ה-ID שלו
        public async Task<User> GetUserByIdAsync(int id)
        {
            return await _context.Users.FindAsync(id);
        }

        // שליפת משתמש לפי אימייל (שימושי מאוד ל-Login ובדיקת כפילויות)
        public async Task<User> GetUserByEmailAsync(string email)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
        }

        // הוספת משתמש חדש (הרשמה)
        public async Task AddUserAsync(User user)
        {
            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync(); // שמירה סופית ב-DB
        }

        // עדכון פרטי משתמש קיים
        public async Task UpdateUserAsync(User user)
        {
            _context.Users.Update(user);
            await _context.SaveChangesAsync();
        }

        // מחיקת משתמש לפי ID
        public async Task DeleteUserAsync(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user != null)
            {
                _context.Users.Remove(user);
                await _context.SaveChangesAsync();
            }
        }
    }
}
