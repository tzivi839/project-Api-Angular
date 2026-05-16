using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using project_server.BLL.interfaces;
using project_server.Models.DTO;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace project_server.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GiftsController : ControllerBase
    {
        private readonly IGiftBll _giftBll;
        private readonly ILogger<GiftsController> _logger;

        public GiftsController(IGiftBll giftBll, ILogger<GiftsController> logger)
        {
            _giftBll = giftBll;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<GiftDto>>> GetAll(
            [FromQuery] string? name,
            [FromQuery] string? donorName,
            [FromQuery] int? minPurchasers)
        {
            try
            {
                var gifts = await _giftBll.GetAllGiftsAsync(name, donorName, minPurchasers);
                return Ok(gifts); // כאן זה בסדר כי זה מערך נתונים
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching gifts");
                return StatusCode(500, "אירעה שגיאה בשליפת המתנות");
            }
        }

        [HttpPost]
        [Authorize(Roles = "manager")]
        public async Task<ActionResult> Post([FromBody] GiftDto giftDto)
        {
            try
            {
                if (giftDto == null) return BadRequest("נתוני מתנה חסרים");
                await _giftBll.AddGiftAsync(giftDto);
                return Ok("המתנה נוספה בהצלחה"); // מחזיר סטרינג נקי לאנגולר
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding gift");
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "manager")]
        public async Task<ActionResult> Delete(int id)
        {
            try
            {
                await _giftBll.DeleteGiftAsync(id);
                return Ok("נמחק בהצלחה"); // מחזיר סטרינג נקי לאנגולר
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting gift {Id}", id);
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<GiftDto>> GetById(int id)
        {
            try
            {
                var giftDto = await _giftBll.GetGiftByIdAsync(id);
                if (giftDto == null) return NotFound("מתנה לא נמצאה");
                return Ok(giftDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting gift {Id}", id);
                return StatusCode(500, "שגיאה בשליפת המתנה");
            }
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "manager")]
        public async Task<IActionResult> Update(int id, [FromBody] GiftDto giftDto)
        {
            try
            {
                if (id != giftDto.Id) return BadRequest("חוסר התאמה במזהה המתנה");
                await _giftBll.UpdateGiftAsync(giftDto);
                return Ok("המתנה עודכנה בהצלחה"); // מחזיר סטרינג נקי לאנגולר
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating gift {Id}", id);
                return StatusCode(500, ex.Message);
            }
        }
    }
}