using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuickZeit.Core.Models
{
    public class TimeEntry
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public DateTime Date { get; set; }

        [Required]
        public TimeSpan StartTime { get; set; }

        [Required]
        public TimeSpan EndTime { get; set; }

        // Duration of the break in minutes
        public int BreakDuration { get; set; }

        [Required]
        public string Status { get; set; }

        [Required]
        public int ProjectId { get; set; }
        public virtual Project Project { get; set; }

        public string Comments { get; set; }

        [Required]
        public int UserId { get; set; }
        public virtual User User { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Computed property, not mapped to the database
        [NotMapped]
        public double WorkingHours
        {
            get
            {
                double totalMinutes = (EndTime - StartTime).TotalMinutes - BreakDuration;
                return Math.Round(totalMinutes / 60, 2);
            }
        }
    }
}
