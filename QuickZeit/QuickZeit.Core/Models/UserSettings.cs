using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuickZeit.Core.Models
{
    public class UserSettings
    {
        [Key, ForeignKey("User")]
        public int UserId { get; set; }

        public string AvatarName { get; set; }
        public string Theme { get; set; }

        public double WeeklyWorkingHours { get; set; } = 40.0; // Default to 40 hours
        public double DailyWorkingHours { get; set; } = 8.0;   // Default to 8 hours
        public int AnnualVacationDays { get; set; } = 20;      // Default to 20 vacation days
        public int RemainingVacationDays { get; set; } = 0;    // Default to 0 remaining vacation days

        public string WorkingDays { get; set; } = "[]";

        public virtual User User { get; set; }
    }
}
