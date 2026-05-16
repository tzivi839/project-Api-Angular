using AutoMapper;
using project_server.BLL.interfaces;
using project_server.DAL.Interfaces;
using project_server.Models;
using project_server.Models.DTO;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace project_server.BLL
{
    public class UserBll : IUserBll
    {
        private readonly IUserDal _userDal;
        private readonly IMapper _mapper;
        // חשוב: המפתח חייב להיות זהה למה שכתבת ב-Program.cs!
        private readonly string _secretKey = "YourSuperSecretKey1234567890123456";

        public UserBll(IUserDal userDal, IMapper mapper)
        {
            _userDal = userDal;
            _mapper = mapper;
        }

        // --- פונקציית התחברות שמחזירה Token ---
    public async Task<UserDto?> LoginAsync(string email, string password)
    {
        var user = await _userDal.GetUserByEmailAsync(email);

            if (user != null && BCrypt.Net.BCrypt.Verify(password, user.Password))
            {
            // 1. הופכים את המשתמש מה-DB ל-UserDto בעזרת המאפר
            var userDto = _mapper.Map<UserDto>(user);

            // 2. יוצרים את הטוקן ושומרים אותו בתוך השדה החדש ב-DTO
            userDto.Token = GenerateJwtToken(user);

            // 3. מחזירים את האובייקט המלא
            return userDto;
        }
        return null; 
    }

        // --- פונקציית עזר ליצירת ה-JWT ---
        private string GenerateJwtToken(User user)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes("YourSuperSecretKey1234567890123456");

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                    new Claim(ClaimTypes.Email, user.Email),
                    new Claim(ClaimTypes.Role, user.Role) // כאן נשמר התפקיד (manager/customer)
                }),
                Expires = DateTime.UtcNow.AddDays(7), // הטוקן יפוג אחרי שבוע
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }

        public async Task RegisterAsync(UserDto userDto, string password)
        {
            var existingUser = await _userDal.GetUserByEmailAsync(userDto.Email);
            if (existingUser != null)
            {
                throw new Exception("משתמש עם אימייל זה כבר קיים במערכת");
            }

            var user = _mapper.Map<User>(userDto);

            // הצפנת הסיסמה לפני השמירה!
            user.Password = BCrypt.Net.BCrypt.HashPassword(password);

            user.Role = "customer";
            await _userDal.AddUserAsync(user);
        }

        public async Task<IEnumerable<UserDto>> GetAllUsersAsync()
        {
            var users = await _userDal.GetAllUsersAsync();
            return _mapper.Map<IEnumerable<UserDto>>(users);
        }

        public async Task<UserDto?> GetUserByIdAsync(int id)
        {
            var user = await _userDal.GetUserByIdAsync(id);
            return _mapper.Map<UserDto>(user);
        }

        public async Task DeleteUserAsync(int id)
        {
            // אנחנו פשוט קוראים ל-DAL ואומרים לו למחוק את המשתמש עם ה-ID הזה
            await _userDal.DeleteUserAsync(id);
        }

        public async Task UpdateUserAsync(UserDto userDto)
        {
            // המרה מ-DTO למודל User (השתמשי בשם המשתנה של ה-Mapper שלך, בדרך כלל _mapper)
            var userModel = _mapper.Map<User>(userDto);

            // קריאה ל-DAL (כבר אמרת שיש לך שם עדכון)
            await _userDal.UpdateUserAsync(userModel);
        }
    }
}