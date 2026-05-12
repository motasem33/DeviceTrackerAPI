using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DeviceTrackerAPI.Models
{
    public class DeviceLog
    {
        [Key]
        public int Id { get; set; }

        // هذا الحقل يربط السجل بالجهاز المعين
        [Required]
        public int DeviceId { get; set; }

        // نوع الحركة: Login أو Logout
        [Required]
        public string Action { get; set; } = string.Empty;

        // وقت وتاريخ حدوث العملية
        public DateTime Timestamp { get; set; }

        // علاقة برمجية لسهولة الوصول لبيانات الجهاز من السجل (اختياري)
        [ForeignKey("DeviceId")]
        public Device? Device { get; set; }
    }
}