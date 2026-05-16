using AutoMapper;
using project_server.BLL.interfaces;
using project_server.DAL.Interfaces;
using project_server.Models;
using project_server.Models.DTO;

namespace project_server.BLL
{
    public class DonorBll : IDonorBll
    {
        private readonly IDonorDal _donorDal;
        private readonly IMapper _mapper;

        public DonorBll(IDonorDal donorDal, IMapper mapper)
        {
            _donorDal = donorDal;
            _mapper = mapper;
        }

        public async Task<IEnumerable<DonorDto>> GetAllDonorsAsync(string? name = null, string? email = null, string? giftName = null)
        {
            // 1. קבלת הנתונים הגולמיים מה-DAL (האובייקטים מה-SQL)
            var donors = await _donorDal.GetAllAsync();

            // 2. המרה ל-DTO (כדי שנוכל לעבוד עם השדות הנוחים שיצרנו במיפוי)
            var donorDtos = _mapper.Map<IEnumerable<DonorDto>>(donors);

            // 3. סינון לפי שם (רק אם המשתמש שלח שם לחיפוש)
            if (!string.IsNullOrEmpty(name))
            {
                donorDtos = donorDtos.Where(d => d.Name.Contains(name, StringComparison.OrdinalIgnoreCase));
            }

            // 4. סינון לפי אימייל
            if (!string.IsNullOrEmpty(email))
            {
                donorDtos = donorDtos.Where(d => d.Email != null && d.Email.Contains(email, StringComparison.OrdinalIgnoreCase));
            }

            // 5. סינון לפי שם מתנה (כאן אנחנו בודקים בתוך רשימת המתנות של כל תורם)
            if (!string.IsNullOrEmpty(giftName))
            {
                donorDtos = donorDtos.Where(d => d.GiftNames != null &&
                                           d.GiftNames.Any(gn => gn.Contains(giftName, StringComparison.OrdinalIgnoreCase)));
            }

            return donorDtos;
        }

        public async Task<DonorDto?> GetDonorByIdAsync(int id)
        {
            var donor = await _donorDal.GetByIdAsync(id);
            return _mapper.Map<DonorDto>(donor);
        }

        public async Task AddDonorAsync(DonorDto donorDto)
        {
            var donor = _mapper.Map<Donor>(donorDto);
            await _donorDal.AddAsync(donor);
        }

        public async Task UpdateDonorAsync(int id, DonorDto donorDto)
        {
            // 1. קודם כל מקבלים את הישות הקיימת מה-DAL
            var existingDonor = await _donorDal.GetByIdAsync(id);
            if (existingDonor == null) return;

            // 2. מעדכנים את הנתונים מה-DTO לישות (אפשר גם להשתמש ב-Mapper)
            existingDonor.Name = donorDto.Name;
            existingDonor.Email = donorDto.Email;
         

            // 3. שולחים ל-DAL לשמירה
            await _donorDal.UpdateAsync(existingDonor);
        }

        public async Task DeleteDonorAsync(int id)
        {
            // פשוט קוראים למחיקה ב-DAL
            await _donorDal.DeleteAsync(id);
        }
    }
}