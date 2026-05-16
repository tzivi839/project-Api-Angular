using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using project_server.BLL.interfaces;
using project_server.Models.DTO;
using System;
using System.Collections.Generic;
using System.Linq; // חשוב עבור FirstOrDefault
using System.Threading.Tasks;

namespace project_server.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUserBll _userBll;

        public UsersController(IUserBll userBll)
        {
            _userBll = userBll;
        }

        [HttpGet]
        [Authorize(Roles = "manager")]
        public async Task<ActionResult<IEnumerable<UserDto>>> GetAll()
        {
            try
            {
                var users = await _userBll.GetAllUsersAsync();
                return Ok(users);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"שגיאה בשליפת משתמשים: {ex.Message}");
            }
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "manager")]
        public async Task<ActionResult<UserDto>> GetById(int id)
        {
            try
            {
                var user = await _userBll.GetUserByIdAsync(id);
                if (user == null) return NotFound("משתמש לא נמצא");
                return Ok(user);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"שגיאה בשליפת המשתמש: {ex.Message}");
            }
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(string email, string password)
        {
            try
            {
                var token = await _userBll.LoginAsync(email, password);
                if (token == null) return Unauthorized("אימייל או סיסמה שגויים");

                var users = await _userBll.GetAllUsersAsync();
                var currentUser = users.FirstOrDefault(u => u.Email == email);

                // ב-Login אנחנו מחזירים אובייקט כי האנגולר צריך לפרק אותו לטוקן ותפקיד
                // אם גם כאן האנגולר מצפה ל-text, נצטרך לעשות שינוי קטן באנגולר, 
                // אבל בד"כ לוגין הוא חריג שעובד עם JSON.
                return Ok(new
                {
                    token = token,
                    role = currentUser?.Role
                });
            }
            catch (Exception ex)
            {
                return BadRequest($"שגיאה בתהליך ההתחברות: {ex.Message}");
            }
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] UserDto userDto, [FromQuery] string password)
        {
            try
            {
                if (!ModelState.IsValid) return BadRequest("נתונים לא תקינים");

                await _userBll.RegisterAsync(userDto, password);
                return Ok("המשתמש נרשם בהצלחה"); // טקסט נקי לאנגולר
            }
            catch (Exception ex)
            {
                return BadRequest($"שגיאה ברישום: {ex.Message}");
            }
        }

        [HttpPut]
        [Authorize]
        public async Task<IActionResult> Update([FromBody] UserDto userDto)
        {
            try
            {
                await _userBll.UpdateUserAsync(userDto);
                return Ok("פרטי המשתמש עודכנו בהצלחה במערכת"); // טקסט נקי לאנגולר
            }
            catch (Exception ex)
            {
                return BadRequest($"שגיאה בעדכון פרטים: {ex.Message}");
            }
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "manager")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _userBll.DeleteUserAsync(id);
                return Ok("המשתמש נמחק בהצלחה על ידי המנהל"); // טקסט נקי לאנגולר
            }
            catch (Exception ex)
            {
                return BadRequest($"שגיאה במחיקת משתמש: {ex.Message}");
            }
        }
    }
}