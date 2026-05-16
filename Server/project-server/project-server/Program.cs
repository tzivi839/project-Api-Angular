    using Microsoft.EntityFrameworkCore;
using project_server.BLL.interfaces;
using project_server.BLL;
using project_server.DAL;
using project_server.DAL.Contexts;
using project_server.DAL.Interfaces;
using AutoMapper;
using project_server.DAL.interfaces;
using project_server.BLL.Services;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
// כאן יבואו ה-using של ה-JWT וה-IdentityModel (כשתכתבי את הקוד הם יתווספו)

var builder = WebApplication.CreateBuilder(args);

// --- 1. רישום AutoMapper ---
builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());

// --- 2. רישום שכבת ה-DAL ---
builder.Services.AddScoped<IUserDal, UserDal>();
builder.Services.AddScoped<IGiftDal, GiftDal>();
builder.Services.AddScoped<IDonorDal, DonorDal>();
builder.Services.AddScoped<IOrderDal, OrderDal>();
builder.Services.AddScoped<IRaffleDal, RaffleDal>();

// --- 3. רישום שכבת ה-BLL ---
builder.Services.AddScoped<IUserBll, UserBll>();
builder.Services.AddScoped<IGiftBll, GiftBll>();
builder.Services.AddScoped<IDonorBll, DonorBll>();
builder.Services.AddScoped<IOrderBll, OrderBll>();
builder.Services.AddScoped<IRaffleBll, RaffleBll>();
builder.Services.AddScoped<EmailService>();

// ==========================================================
// משימה 1: כאן את צריכה להוסיף את הגדרות ה-JWT (AddAuthentication)
// זכרי: להגדיר את ה-Key, את ה-Scheme ואת ה-ValidationParameters
// ==========================================================
//החותמת של הטוקנים שיווצרו לי במערכת - הגדרת המפתח הסודי
var key = Encoding.ASCII.GetBytes("YourSuperSecretKey1234567890123456");
// הגדרת מערכת האימות: אנחנו קובעים שהשרת יזהה משתמשים לפי טוקן (JWT)
// ושבכל פעם שמישהו ינסה לגשת למשאב חסום, המערכת תדרוש ממנו את הטוקן הזה.
builder.Services.AddAuthentication(options =>
{
    //הגדרת בררת מחלדל היא לנסות לזהות את המשתמש מחזיק טוקן מסוג JWTBEARER
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme; ;
    //כמשתמש לא מזוהה מנסה להיכנס לדף נעול השרת עוצר אותו !
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme ;
})
.AddJwtBearer(options =>
{
    //שמירת הטוקן בזיכרון של הבקשה כדי שנוכל להשתמש במידע שלו בהמשך
    options.SaveToken = true;
    // הגדרת הפרמטרים לבדיקת תקינות הטוקן
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(key),
        ValidateIssuer = false, // מבטל בדיקת מנפיק
        ValidateAudience = false, // זה התיקון הקריטי! מבטל בדיקת קהל יעד
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero
    };
});
// --- 5. הגדרות API ו-Swagger ---
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// ==========================================================
// משימה 2: כאן יבואו הגדרות ה-AddSwaggerGen (המנעול של ה-Bearer)
// זה הקטע הארוך שמאפשר ל-Swagger לשלוח את הטוקן ב-Header
// ==========================================================
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter 'Bearer' [space] and then your valid token.\r\n\r\nExample: \"Bearer eyJhbGciOiJIUzI1NiJ9\""
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            new string[] {}
        }
    });
});

// --- 6. חיבור למסד הנתונים SQL Server ---
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));


// בתוך ה-ConfigureServices
builder.Services.AddCors(options => {
    options.AddPolicy("AllowAll", policy => {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});



var app = builder.Build();


// למטה, אחרי app.UseRouting()
app.UseCors("AllowAll");


// הוספת המידלוואר לטיפול בשגיאות - חייב להיות ראשון!
app.UseMiddleware<p_server.Middlewares.ExceptionMiddleware>();
// --- 7. הגדרת ה-Pipeline ---

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}



app.UseHttpsRedirection();

// --- הוספת השורה הזו כאן ---
app.UseRouting();

// שומר 1: בודק "מי אתה?"
app.UseAuthentication();
// שומר 2: בודק "מה מותר לך?"
app.UseAuthorization();

app.MapControllers();

app.Run();