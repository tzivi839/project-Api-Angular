using Microsoft.EntityFrameworkCore;
using project_server.DAL.Contexts;
using project_server.DAL.Interfaces;
using project_server.Models;

namespace project_server.DAL
{
    public class GiftDal : IGiftDal
    {
        private readonly AppDbContext _context;

        public GiftDal(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Gift>> GetAllAsync()
        {
            // מביא את המתנות יחד עם פרטי התורם וההזמנות (כדי לספור רוכשים)
            return await _context.Gifts
                .Include(g => g.Donor)
                .Include(g => g.Orders)
                .Include(g => g.WinnerUser)
                .ToListAsync();
        }

        public async Task<Gift> GetByIdAsync(int id)
        {
            return await _context.Gifts
                .Include(g => g.Donor)
                .Include(g => g.Orders)
                .FirstOrDefaultAsync(g => g.Id == id);
        }

        public async Task AddAsync(Gift gift)
        {
            await _context.Gifts.AddAsync(gift);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Gift gift)
        {
            _context.Gifts.Update(gift);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var gift = await _context.Gifts.FindAsync(id);
            if (gift != null)
            {
                _context.Gifts.Remove(gift);
                await _context.SaveChangesAsync();
            }
        }
    }
}