using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using project_server.BLL.interfaces;
using project_server.Models.DTO;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace project_server.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "manager")]
    public class RafflesController : ControllerBase
    {
        private readonly IRaffleBll _raffleBll;
        private readonly ILogger<RafflesController> _logger;

        public RafflesController(IRaffleBll raffleBll, ILogger<RafflesController> logger)
        {
            _raffleBll = raffleBll;
            _logger = logger;
        }

        // ביצוע הגרלה למתנה ספציפית
        [HttpPost("run/{giftId}")]
        public async Task<ActionResult> RunRaffle(int giftId)
        {
            try
            {
                var result = await _raffleBll.RunRaffleAsync(giftId);

                if (result == null)
                {
                    // החזרת טקסט פשוט במקום אובייקט JSON
                    return Ok("לא ניתן לבצע הגרלה: ייתכן והיא כבר בוצעה או שאין מספיק כרטיסים ששולמו");
                }

                // אם ההגרלה הצליחה, נחזיר הודעת הצלחה בטקסט (או את האובייקט אם האנגולר מצפה לו)
                // בגלל ה-responseType: 'text', עדיף להחזיר סטרינג
                return Ok("ההגרלה בוצעה בהצלחה!");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "שגיאה בזמן הרצת הגרלה למתנה {GiftId}", giftId);
                return StatusCode(500, "אירעה שגיאה פנימית בשרת בזמן ביצוע ההגרלה");
            }
        }

        // דוח זוכים
        [HttpGet("winners")]
        public async Task<ActionResult<List<RaffleResultDto>>> GetWinnersReport()
        {
            try
            {
                var report = await _raffleBll.GetWinnersReportAsync();
                return Ok(report); // כאן מחזירים רשימה - האנגולר בד"כ יודע להפוך אותה למערך אוטומטית
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "שגיאה בשליפת דוח זוכים");
                return StatusCode(500, "שגיאה בשליפת נתוני הזוכים");
            }
        }

        // דוח הכנסות
        [HttpGet("income-report")]
        public async Task<ActionResult<IncomeReportDto>> GetIncomeReport()
        {
            try
            {
                var report = await _raffleBll.GetIncomeReportAsync();
                return Ok(report);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "שגיאה ביצירת דוח הכנסות");
                return StatusCode(500, "שגיאה בחישוב דוח ההכנסות");
            }
        }

    }
}