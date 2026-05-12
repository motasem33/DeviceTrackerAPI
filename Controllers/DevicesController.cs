using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using DeviceTrackerAPI.Data;
using DeviceTrackerAPI.Models;
using DeviceTrackerAPI.Hubs;
using Microsoft.EntityFrameworkCore;

namespace DeviceTrackerAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DevicesController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IHubContext<DeviceHub> _hubContext;

        public DevicesController(AppDbContext context, IHubContext<DeviceHub> hubContext)
        {
            _context = context;
            _hubContext = hubContext;
        }

        // استقبال تحديث من الجهاز (الـ 150 جهاز)
        [HttpPost("update-status")]
        public async Task<IActionResult> UpdateStatus([FromBody] Device statusUpdate)
        {
            // البحث عن الجهاز باستخدام الـ MacAddress
            var device = await _context.Devices.FirstOrDefaultAsync(d => d.MacAddress == statusUpdate.MacAddress);

            if (device == null)
            {
                device = statusUpdate;
                device.LastSeen = DateTime.Now;
                _context.Devices.Add(device);
            }
            else
            {
                device.IsOnline = statusUpdate.IsOnline;
                device.LastSeen = DateTime.Now;
                device.IPAddress = statusUpdate.IPAddress;
                device.Name = statusUpdate.Name;
            }

            // حفظ التغيرات أولاً للحصول على DeviceId
            await _context.SaveChangesAsync();

            // إضافة سجل للحركة (Log)
            var log = new DeviceLog
            {
                DeviceId = device.Id,
                Action = device.IsOnline ? "Login" : "Logout",
                Timestamp = DateTime.Now
            };

            _context.Logs.Add(log);
            await _context.SaveChangesAsync();

            // إرسال تحديث لحظي للآدمن (SignalR)
            await _hubContext.Clients.All.SendAsync("ReceiveStatus", device.Name, device.IsOnline);

            return Ok(new { message = "تم تحديث الحالة بنجاح" });
        }

        // جلب كل الأجهزة لعرضها في لوحة التحكم
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Device>>> GetDevices()
        {
            return await _context.Devices.ToListAsync();
        }

        // --- الدوال الجديدة التي تم إضافتها لخدمة لوحة التحكم ---

        // 1. جلب سجل الحركات (آخر 50 حركة)
        [HttpGet("logs")]
        public async Task<IActionResult> GetLogs()
        {
            var logs = await _context.Logs
                .OrderByDescending(l => l.Timestamp)
                .Take(50)
                .Select(l => new {
                    // جلب اسم الجهاز المرتبط بهذا السجل
                    DeviceName = _context.Devices.Where(d => d.Id == l.DeviceId).Select(d => d.Name).FirstOrDefault(),
                    l.Action,
                    l.Timestamp
                })
                .ToListAsync();

            return Ok(logs);
        }

        // 2. جلب قائمة المدراء المسجلين في النظام
        [HttpGet("users")]
        public async Task<IActionResult> GetAdmins()
        {
            var admins = await _context.Users
                .Select(u => new {
                    u.FullName,
                    u.Email,
                    u.CreatedAt
                })
                .ToListAsync();

            return Ok(admins);
        }
    }
}