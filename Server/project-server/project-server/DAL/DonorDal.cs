using Microsoft.EntityFrameworkCore;
using project_server.DAL.Contexts;
using project_server.DAL.Interfaces;
using project_server.Models;

namespace project_server.DAL
{
    public class DonorDal : IDonorDal
    {
        private readonly AppDbContext _context;

        public DonorDal(AppDbContext context)
        {
            _context = context;
        }
        //פונקציה שמציגה את כל התורמים כלל המתנות שהם תרמו 
        public async Task<IEnumerable<Donor>> GetAllAsync()
        {
            return await _context.Donors.Include(d => d.Gifts).ToListAsync();
        }
        //פונקציה שמביאה תורם מסוים לפי ID יחודי 
        public async Task<Donor?> GetByIdAsync(int id)
        {
            return await _context.Donors.Include(d => d.Gifts).FirstOrDefaultAsync(d => d.Id == id);
        }
        //פונקציה הוספת תורם 
        public async Task AddAsync(Donor donor)
        {
            await _context.Donors.AddAsync(donor);
            await _context.SaveChangesAsync();
        }
        //פונקציה שמעדכנת תורם 
        public async Task UpdateAsync(Donor donor)
        {
            _context.Entry(donor).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }
        //מחיקת תורם
        public async Task DeleteAsync(int id)
        {
            var donor = await _context.Donors.FindAsync(id);
            if (donor != null)
            {
                _context.Donors.Remove(donor);
                await _context.SaveChangesAsync();
            }
        }
    }
}