using Microsoft.AspNetCore.Mvc;
using project_server.BLL.interfaces;
using project_server.Models.DTO;
using Microsoft.AspNetCore.Authorization;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace project_server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderBll _orderBll;
        private readonly ILogger<OrdersController> _logger;

        public OrdersController(IOrderBll orderBll, ILogger<OrdersController> logger)
        {
            _logger = logger;
            _orderBll = orderBll;
        }

        // --- פונקציות הנהלה ---

        [HttpGet]
        [Authorize(Roles = "manager")]
        public async Task<ActionResult<IEnumerable<OrderDto>>> GetAll([FromQuery] string? sortBy = null)
        {
            try
            {
                var orders = await _orderBll.GetAllOrdersAsync(sortBy);
                return Ok(orders); // רשימות נשארות כרגיל, אנגולר יודע לטפל במערכים
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "שגיאה בשליפת כל ההזמנות");
                return StatusCode(500, "אירעה שגיאה בשרת בשליפת ההזמנות");
            }
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "manager")]
        public async Task<ActionResult<OrderDto>> GetById(int id)
        {
            try
            {
                var order = await _orderBll.GetOrderByIdAsync(id);
                if (order == null) return NotFound("הזמנה לא נמצאה");
                return Ok(order);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "שגיאה בשליפת הזמנה {Id}", id);
                return StatusCode(500, "שגיאה פנימית בשליפת נתוני ההזמנה");
            }
        }

        // --- פונקציות לקוח ---
        [Authorize]
        [HttpPost("add-to-cart")]
        public async Task<ActionResult> AddOrder([FromBody] OrderDto orderDto)
        {
            try
            {
                if (orderDto == null) return BadRequest("נתוני הזמנה חסרים");

                await _orderBll.AddOrderAsync(orderDto);
                return Ok("הפריט נוסף לסל בהצלחה"); // מחזיר טקסט נקי
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "שגיאה בהוספת פריט לסל");
                return BadRequest(ex.Message); // מחזיר את הודעת השגיאה כטקסט
            }
        }

        [HttpPost("confirm/{userId}")]
        [Authorize]
        public async Task<ActionResult> ConfirmPurchase(int userId)
        {
            try
            {
                await _orderBll.ConfirmPurchaseAsync(userId);
                return Ok("הרכישה אושרה בהצלחה"); // מחזיר טקסט נקי
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "שגיאה באישור רכישה למשתמש {UserId}", userId);
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        [Authorize]
        public async Task<ActionResult> Delete(int id)
        {
            try
            {
                var deleted = await _orderBll.DeleteOrderAsync(id);
                if (!deleted) return NotFound("ההזמנה לא נמצאה או שכבר שולמה");

                return Ok("הפריט הוסר מהסל בהצלחה"); // מחזיר טקסט נקי
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "שגיאה במחיקת הזמנה {Id}", id);
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("cart/{userId}")]
        [Authorize]
        public async Task<ActionResult<IEnumerable<OrderDto>>> GetUserCart(int userId)
        {
            try
            {
                var userOrders = await _orderBll.GetOrdersByUserIdAsync(userId);
                return Ok(userOrders);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "שגיאה בשליפת עגלה");
                return StatusCode(500, "שגיאה בשליפת נתוני העגלה");
            }
        }
    }
}