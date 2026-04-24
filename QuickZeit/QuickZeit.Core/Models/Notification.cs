using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuickZeit.Core.Models
{
    public class Notification
    {
        [Key]
        public int NotificationId { get; set; }

        [Required]
        public string NotificationType { get; set; }

        [Required]
        public string Message { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public bool IsRead { get; set; } = false;

        public int? UserId { get; set; }
        public virtual User User { get; set; }

        public int? ProjectId { get; set; }
        public virtual Project Project { get; set; }
    }
}
