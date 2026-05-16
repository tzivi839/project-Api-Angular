using project_server.Models.DTO;

namespace project_server.BLL.interfaces
{
    public interface IUserBll
    {
        // שימי לב לשינוי: הפונקציה מחזירה עכשיו Task של string (הטוקן) במקום UserDto
        // זה קריטי כדי שהקוד יתקמפל עם ה-BLL החדש שכתבנו
        Task<UserDto?> LoginAsync(string email, string password);

        // רישום משתמש חדש
        Task RegisterAsync(UserDto userDto, string password);

        // שליפת כל המשתמשים (לשימוש המנהל)
        Task<IEnumerable<UserDto>> GetAllUsersAsync();

        // שליפת משתמש לפי ID
        Task<UserDto?> GetUserByIdAsync(int id);

        Task UpdateUserAsync(UserDto userDto);

        Task DeleteUserAsync(int id);
    }
}