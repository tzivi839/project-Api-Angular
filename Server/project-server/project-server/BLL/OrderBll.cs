using AutoMapper;
using Microsoft.EntityFrameworkCore;
using project_server.BLL.interfaces;
using project_server.DAL;
using project_server.DAL.Interfaces;
using project_server.Models;
using project_server.Models.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace project_server.BLL
{
    public class OrderBll : IOrderBll
    {
        private readonly IOrderDal _orderDal;
        private readonly IMapper _mapper;
        private readonly IGiftDal _giftDal;

        public OrderBll(IOrderDal orderDal, IGiftDal giftDal, IMapper mapper)
        {
            _orderDal = orderDal;
            _mapper = mapper; 
            _giftDal = giftDal;
        }

        // 1. שליפת כל ההזמנות + לוגיקת מיון
        public async Task<IEnumerable<OrderDto>> GetAllOrdersAsync(string? sortBy = null)
        {
            // 1. ה-DAL מביא הכל (כולל סטטוס 0), כדי לא להרוס את הסל
            var orders = await _orderDal.GetAllAsync();

            // 2. כאן הקסם: אנחנו מסננים *רק* את מה ששולם (Status == 1) 
            // לפני שאנחנו שולחים את זה למסך המנהל או לדוחות
            var confirmedOrders = orders.Where(o => (int)o.Status == 1);

            // 3. ממשיכים עם המיפוי (Map) על הרשימה המסוננת בלבד
            var orderDtos = _mapper.Map<IEnumerable<OrderDto>>(confirmedOrders);

            if (sortBy?.ToLower() == "popular")
            {
                // החישוב כאן יהיה מדויק כי הוא מבוסס רק על הזמנות ששולמו
                var giftPopularity = orderDtos
                    .GroupBy(o => o.GiftId)
                    .Select(g => new { GiftId = g.Key, TotalSold = g.Sum(o => o.Quantity) })
                    .ToDictionary(x => x.GiftId, x => x.TotalSold);

                orderDtos = orderDtos
                    .OrderByDescending(o => giftPopularity.ContainsKey(o.GiftId) ? giftPopularity[o.GiftId] : 0)
                    .ThenBy(o => o.GiftId);
            }
            else if (sortBy?.ToLower() == "expensive")
            {
                orderDtos = orderDtos.OrderByDescending(o => o.GiftPrice);
            }

            return orderDtos;
        }
        // 2. שליפת הזמנה ספציפית
        public async Task<OrderDto> GetOrderByIdAsync(int id)
        {
            var order = await _orderDal.GetByIdAsync(id);
            return order == null ? null : _mapper.Map<OrderDto>(order);
        }

        // 3. צפייה ברכישות עבור מתנה ספציפית (עונה על דרישת "עבור כל מתנה")
        public async Task<IEnumerable<OrderDto>> GetOrdersByGiftIdAsync(int giftId)
        {
            var allOrders = await _orderDal.GetAllAsync();

            // מסננים רק את המתנה המבוקשת ורק מה ששולם
            var filteredOrders = allOrders.Where(o => o.GiftId == giftId && o.Status == OrderStatus.Paid);

            return _mapper.Map<IEnumerable<OrderDto>>(filteredOrders);
        }

        // 4. הוספה לסל
        // 4. הוספה לסל (עם חסימת הגרלה)
        public async Task AddOrderAsync(OrderDto orderDto)
        {
            // א. נשלוף את המתנה כדי לבדוק אם היא כבר הוגרלה
            var gift = await _giftDal.GetByIdAsync(orderDto.GiftId);

            if (gift == null)
            {
                throw new Exception("המתנה לא נמצאה במערכת.");
            }

            // ב. הבדיקה הקריטית: אם הוגרל - זורקים שגיאה שתגיע לאנגולר
            if (gift.IsDrawn)
            {
                throw new Exception("מצטערים, ההגרלה על מתנה זו כבר בוצעה. לא ניתן לרכוש כרטיסים נוספים.");
            }

            // ג. אם הכל בסדר, ממשיכים כרגיל
            var order = _mapper.Map<Order>(orderDto);
            order.OrderDate = DateTime.Now;
            order.Status = OrderStatus.Draft; // מתחיל כטיוטה בסל

            await _orderDal.AddAsync(order);
        }

        // 5. אישור רכישה (סגירת סל)
        public async Task ConfirmPurchaseAsync(int userId)
        {
            var allOrders = await _orderDal.GetAllAsync();
            var userDrafts = allOrders.Where(o => o.UserId == userId && o.Status == OrderStatus.Draft).ToList();

            if (userDrafts.Any())
            {
                foreach (var order in userDrafts)
                {
                    order.Status = OrderStatus.Paid; // שינוי ל"שולם"
                }
                await _orderDal.UpdateRangeAsync(userDrafts);
            }
        }

        // 6. מחיקה עם הגנה
        public async Task<bool> DeleteOrderAsync(int id)
        {
            var order = await _orderDal.GetByIdAsync(id);
            if (order == null) return false;

            // אסור למחוק הזמנה שכבר שולמה!
            if (order.Status != OrderStatus.Draft)
            {
                throw new Exception("לא ניתן למחוק רכישה שכבר בוצעה ושולמה.");
            }

            await _orderDal.DeleteAsync(id);
            return true;
        }
        public async Task<IEnumerable<OrderDto>> GetOrdersByUserIdAsync(int userId)
        {
            var allOrders = await _orderDal.GetAllAsync();

            // כאן נכנס השינוי: סינון לפי משתמש וגם לפי סטטוס 0 (בסל)
            var userOrders = allOrders.Where(o => o.UserId == userId && o.Status == 0).ToList();

            return _mapper.Map<IEnumerable<OrderDto>>(userOrders);
        }
    }
}