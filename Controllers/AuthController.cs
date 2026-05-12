using Microsoft.AspNetCore.Mvc;
using DeviceTrackerAPI.Data;
using DeviceTrackerAPI.Models;
using Microsoft.EntityFrameworkCore;
using BC = BCrypt.Net.BCrypt;

namespace DeviceTrackerAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AuthController(AppDbContext context)
        {
            _context = context;
        }

        // 1. تسجيل حساب جديد (Register)
        [HttpPost("register")]
        public async Task<IActionResult> Register(UserDto request)
        {
            if (await _context.Users.AnyAsync(u => u.Email == request.Email))
                return BadRequest(new { message = "هذا البريد مسجل مسبقاً!" });

            var user = new User
            {
                // دمج الاسم الأول والعائلة ليخزنوا في FullName
                FullName = $"{request.FirstName} {request.LastName}",
                Email = request.Email,
                PasswordHash = BC.HashPassword(request.Password),
                CreatedAt = DateTime.Now
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return Ok(new { message = "تم إنشاء الحساب بنجاح!" });
        }

        // 2. تسجيل الدخول (Login)
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto request)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == request.Email);

            if (user == null || !BC.Verify(request.Password, user.PasswordHash))
                return BadRequest(new { message = "البريد أو كلمة المرور غير صحيحة!" });

            return Ok(new
            {
                message = "تم تسجيل الدخول بنجاح!",
                user = user.FullName,
                token = "fake-jwt-token-for-now"
            });
        }

        // --- الدالة الجديدة لجلب كافة المستخدمين (المدراء) ---
        [HttpGet("all-users")]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = await _context.Users
                .OrderByDescending(u => u.CreatedAt)
                .Select(u => new {
                    u.FullName,
                    u.Email,
                    u.CreatedAt
                })
                .ToListAsync();

            return Ok(users);
        }
    }

    // كلاسات نقل البيانات (DTOs) خارج كلاس الـ Controller
    public class UserDto
    {
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
        public string Email { get; set; } = "";
        public string Password { get; set; } = "";
    }

    public class LoginDto
    {
        public string Email { get; set; } = "";
        public string Password { get; set; } = "";
    }
}