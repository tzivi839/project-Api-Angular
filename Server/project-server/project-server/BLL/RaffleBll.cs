using AutoMapper;
using project_server.BLL.interfaces;
using project_server.BLL.Services;
using project_server.DAL.interfaces;
using project_server.Models;
using project_server.Models.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace project_server.BLL
{
    public class RaffleBll : IRaffleBll
    {
        private readonly IRaffleDal _raffleDal;
        private readonly IMapper _mapper;
        private readonly EmailService _emailService;

        public RaffleBll(IRaffleDal raffleDal, IMapper mapper, EmailService emailService)
        {
            _raffleDal = raffleDal;
            _mapper = mapper;
            _emailService = emailService;
        }

        public async Task<RaffleResultDto?> RunRaffleAsync(int giftId)
        {
            // 1. שליפת ההזמנות ששולמו עבור המתנה
            var orders = await _raffleDal.GetPaidOrdersByGiftIdAsync(giftId);

            if (orders == null || !orders.Any()) return null;

            // 2. יצירת הגרלה 
            var lotteryPool = orders.SelectMany(o => Enumerable.Repeat(o, o.Quantity)).ToList();

            // 3. ביצוע ההגרלה האקראית
            var random = new Random();
            var winningOrder = lotteryPool[random.Next(lotteryPool.Count)];

            // 4. שמירת התוצאה בבסיס הנתונים
            var result = new RaffleResult
            {
                GiftId = giftId,
                WinnerUserId = winningOrder.UserId,
                RaffleDate = DateTime.Now
            };
            await _raffleDal.SaveRaffleResultAsync(result);

            // 5. שליחת מייל לזוכה - שימוש בנתונים הכי מעודכנים
            if (winningOrder.User != null)
            {
               // כאן אנחנו משתמשים במייל מהאובייקט שנשלף -ודאי ב - SQL שהמייל של המשתמש תקין!
               //await _emailService.SendWinnerEmailAsync(
               //    winningOrder.User.Email,
               //    winningOrder.User.Name,
               //    winningOrder.Gift?.Name ?? "מתנה מהמכירה הסינית"
               //);
            }

            // 6. החזרת התוצאה ל-Controller - מיפוי האובייקט המנצח ל-DTO
            var response = _mapper.Map<RaffleResultDto>(winningOrder);

            // וידוא שהתאריך מעודכן ב-DTO שחוזר ל-Swagger
            response.RaffleDate = result.RaffleDate;

            return response;
        }

        public async Task<List<RaffleResultDto>> GetWinnersReportAsync()
        {
            var winners = await _raffleDal.GetAllWinnersAsync();
            return _mapper.Map<List<RaffleResultDto>>(winners);
        }
        //פונקציה ליצירת דוחות 
        public async Task<IncomeReportDto> GetIncomeReportAsync()
        {
            var allPaidOrders = await _raffleDal.GetAllPaidOrdersAsync();
            if (allPaidOrders == null || !allPaidOrders.Any())
                return new IncomeReportDto { TotalIncome = 0, TotalTicketsSold = 0 };

            return new IncomeReportDto
            {
                TotalIncome = allPaidOrders.Sum(o => (double)(o.Quantity * (o.Gift?.TicketPrice ?? 0))),
                TotalTicketsSold = allPaidOrders.Sum(o => o.Quantity)
            };
        }
        // בתוך RaffleBll
        public async Task<List<GiftDto>> GetGiftsStatusForManagerAsync()
        {
            // קריאה לפונקציה הקיימת ב-DAL (אין צורך בחדשה!)
            var paidOrders = await _raffleDal.GetAllPaidOrdersAsync();

            // עיבוד הנתונים: הפיכת רשימת הזמנות לרשימת מתנות עם סך כרטיסים
            return paidOrders
                .GroupBy(o => new { o.GiftId, o.Gift.Name })
                .Select(g => new GiftDto
                {
                    Id = g.Key.GiftId,
                    Name = g.Key.Name,
                    Price = g.Sum(o => o.Quantity)
                }).ToList();
        }
    }
}