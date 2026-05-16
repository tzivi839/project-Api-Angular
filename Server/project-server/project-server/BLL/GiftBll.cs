using AutoMapper;
using project_server.BLL.interfaces;
using project_server.DAL.Interfaces;
using project_server.Models;
using project_server.Models.DTO;

namespace project_server.BLL
{
    public class GiftBll : IGiftBll
    {
        private readonly IGiftDal _giftDal;
        private readonly IMapper _mapper;

        public GiftBll(IGiftDal giftDal, IMapper mapper)
        {
            _giftDal = giftDal;
            _mapper = mapper;
        }

        public async Task<IEnumerable<GiftDto>> GetAllGiftsAsync(string? name = null, string? donorName = null, int? minPurchasers = null)
        {
        
            var gifts = await _giftDal.GetAllAsync();
            var giftDtos = _mapper.Map<IEnumerable<GiftDto>>(gifts);

            if (!string.IsNullOrEmpty(name))
                giftDtos = giftDtos.Where(g => g.Name.Contains(name, StringComparison.OrdinalIgnoreCase));

            if (!string.IsNullOrEmpty(donorName))
                giftDtos = giftDtos.Where(g => g.DonorName != null && g.DonorName.Contains(donorName, StringComparison.OrdinalIgnoreCase));

            if (minPurchasers.HasValue)
                giftDtos = giftDtos.Where(g => g.PurchasersCount >= minPurchasers.Value);

            return giftDtos.OrderBy(g => g.Price);
        }

        public async Task<GiftDto> GetGiftByIdAsync(int id)
        {
            var gift = await _giftDal.GetByIdAsync(id);
            return _mapper.Map<GiftDto>(gift);
        }

        public async Task AddGiftAsync(GiftDto giftDto)
        {
            var gift = _mapper.Map<Gift>(giftDto);
            await _giftDal.AddAsync(gift);
        }

        public async Task UpdateGiftAsync(GiftDto giftDto)
        {
            var gift = _mapper.Map<Gift>(giftDto);
            await _giftDal.UpdateAsync(gift);
        }

        public async Task DeleteGiftAsync(int id)
        {
            var gift = await _giftDal.GetByIdAsync(id);
            if (gift != null && gift.Orders.Any(o => o.Status == OrderStatus.Paid))
                throw new Exception("לא ניתן למחוק מתנה שכבר נרכשו עבורה כרטיסים!");
            await _giftDal.DeleteAsync(id);
        }
    }
}