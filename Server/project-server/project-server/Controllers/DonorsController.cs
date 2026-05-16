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
    [Authorize(Roles = "manager")] // רק מנהל מורשה לנהל תורמים
    public class DonorsController : ControllerBase
    {
        private readonly IDonorBll _donorBll;
        private readonly ILogger<DonorsController> _logger;

        public DonorsController(IDonorBll donorBll, ILogger<DonorsController> logger)
        {
            _donorBll = donorBll;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<DonorDto>>> GetAll(
            [FromQuery] string? name = null,
            [FromQuery] string? email = null,
            [FromQuery] string? giftName = null)
        {
            try
            {
                var donors = await _donorBll.GetAllDonorsAsync(name, email, giftName);
                return Ok(donors); // החזרת נתונים (מערך) - תקין באנגולר
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "שגיאה בשליפת רשימת התורמים");
                return StatusCode(500, "אירעה שגיאה בשליפת הנתונים מהשרת.");
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<DonorDto>> GetById(int id)
        {
            try
            {
                var donor = await _donorBll.GetDonorByIdAsync(id);
                if (donor == null)
                {
                    return NotFound($"תורם עם קוד {id} לא נמצא במערכת.");
                }
                return Ok(donor);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "שגיאה בשליפת תורם {Id}", id);
                return StatusCode(500, "שגיאה פנימית בשליפת נתוני התורם.");
            }
        }

        [HttpPost]
        public async Task<ActionResult> Create([FromBody] DonorDto donorDto)
        {
            try
            {
                if (donorDto == null) return BadRequest("נתוני תורם חסרים");

                await _donorBll.AddDonorAsync(donorDto);
                return Ok("התורם נוסף בהצלחה למערכת"); // טקסט פשוט לאנגולר
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "שגיאה בהוספת תורם חדש");
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, [FromBody] DonorDto donorDto)
        {
            try
            {
                if (donorDto == null) return BadRequest("נתוני תורם חסרים לעדכון");

                await _donorBll.UpdateDonorAsync(id, donorDto);
                return Ok("פרטי התורם עודכנו בהצלחה"); // טקסט פשוט לאנגולר
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "שגיאה בעדכון תורם {Id}", id);
                return BadRequest($"שגיאה בעדכון: {ex.Message}");
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            try
            {
                await _donorBll.DeleteDonorAsync(id);
                return Ok("התורם נמחק בהצלחה מהמערכת"); // טקסט פשוט לאנגולר
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "שגיאה במחיקת תורם {Id}", id);
                return BadRequest($"שגיאה במחיקה: {ex.Message}");
            }
        }
    }
}