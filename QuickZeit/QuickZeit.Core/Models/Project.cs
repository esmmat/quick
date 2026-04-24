using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using QuickZeit.Core.Enums;

namespace QuickZeit.Core.Models
{
    public class Project
    {
        [Key]
        public int ProjectId { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public string Status { get; set; } = ProjectStatus.InProgress.ToString(); // Default value

        public virtual ICollection<UserProject> UserProjects { get; set; }
        public virtual ICollection<TimeEntry> TimeEntries { get; set; }
    }
}
