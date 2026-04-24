using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace QuickZeit.Core.Models
{
    public class User
    {
        public int UserId { get; set; }

        [Required]
        public string Email { get; set; }

        [Required]
        public string Name { get; set; }

        public string PasswordHash { get; set; }
        public string Position { get; set; }
        public string Role { get; set; }
        public string Status { get; set; }

        public int? CreatedBy { get; set; }
        public virtual User Creator { get; set; }
        public virtual ICollection<User> CreatedUsers { get; set; }

        public virtual ICollection<TimeEntry> TimeEntries { get; set; }

        public virtual UserSettings UserSettings { get; set; }

        public virtual ICollection<UserProject> UserProjects { get; set; }
    }
}
