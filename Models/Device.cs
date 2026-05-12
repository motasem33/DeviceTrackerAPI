using System;
using System.ComponentModel.DataAnnotations;

namespace DeviceTrackerAPI.Models
{
    public class Device
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        public string IPAddress { get; set; } = string.Empty;

        [Required]
        public string MacAddress { get; set; } = string.Empty; // المعرف الفريد للجهاز

        public string Department { get; set; } = string.Empty; // القسم

        public bool IsOnline { get; set; } // حالة الجهاز الحالية

        public DateTime LastSeen { get; set; } // آخر وقت تواصل فيه مع السيرفر
    }
}