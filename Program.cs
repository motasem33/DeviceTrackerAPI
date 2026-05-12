using DeviceTrackerAPI.Data;
using DeviceTrackerAPI.Models;
using DeviceTrackerAPI.Hubs;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// 1. إعداد قاعدة البيانات (SQL Server)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 2. إعداد SignalR للتنبيهات اللحظية
builder.Services.AddSignalR();

// 3. السماح لأي واجهة (Frontend) أو أجهزة (Agents) بالاتصال بالـ API دون قيود CORS
builder.Services.AddCors(options => {
    options.AddPolicy("AllowAll", b => b
        .AllowAnyMethod()
        .AllowAnyHeader()
        .AllowAnyOrigin());
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// --- تعديل حاسم للمشاركة عبر الشبكة ---
// السماح بالاتصال من أي عنوان IP في الشبكة على البورت 5000
builder.WebHost.UseUrls("http://*:5000");

var app = builder.Build();

// إعداد Swagger لرؤية الـ APIs في المتصفح
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// تفعيل سياسة الـ Cors قبل الـ Authorization
app.UseCors("AllowAll");

// يفضل تعطيل HttpsRedirection مؤقتاً عند العمل على الشبكة المحلية (Local IP) لتجنب مشاكل شهادات الأمان
// app.UseHttpsRedirection(); 

app.UseAuthorization();

app.MapControllers();

// 4. ربط مسار الـ SignalR
app.MapHub<DeviceHub>("/deviceHub");

// تفعيل خدمة الملفات الساكنة لاستضافة admin.html و auth.html داخل مجلد wwwroot
app.UseDefaultFiles();
app.UseStaticFiles();

app.Run();