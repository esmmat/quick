using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using Microsoft.EntityFrameworkCore;
using QuickZeit.Core.Data;
using QuickZeit.Core.Enums;
using QuickZeit.Core.Models;

namespace QuickZeit.Core.Services
{
    public class ProjectsService : IProjectsService
    {
        public async Task<List<Project>> LoadUserProjectsAsync(int userId)
        {
            using (var context = new QuickZeitDbContext())
            {
                return await context.UserProjects
                    .Where(up => up.UserId == userId)
                    .Select(up => up.Project)
                    .ToListAsync();
            }
        }

        public async Task<List<Project>> LoadAllProjectsAsync()
        {
            using (var context = new QuickZeitDbContext())
            {
                return await context.Projects
                    .ToListAsync();
            }
        }

        public async Task<bool> CreateProjectAsync(string projectName)
        {
            using (var context = new QuickZeitDbContext())
            {
                if (string.IsNullOrWhiteSpace(projectName))
                {
                    MessageBox.Show("Projektname darf nicht leer sein.", "Fehler", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return false;
                }

                bool projectExists = await context.Projects.AnyAsync(p => p.Name == projectName);

                if (projectExists)
                {
                    MessageBox.Show("Ein Projekt mit diesem Namen existiert bereits. Bitte wählen Sie einen anderen Namen.",
                        "Doppeltes Projekt",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                    return false;
                }

                var newProject = new Project
                {
                    Name = projectName,
                    Status = ProjectStatus.InProgress.ToString() // Default status
                };

                context.Projects.Add(newProject);
                return await context.SaveChangesAsync() > 0;
            }
        }

        public async Task<bool> UpdateProjectDetailsAsync(int projectId, string newProjectName)
        {
            using (var context = new QuickZeitDbContext())
            {
                if (string.IsNullOrWhiteSpace(newProjectName))
                {
                    MessageBox.Show("Projektname darf nicht leer sein.", "Fehler", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return false;
                }

                var project = await context.Projects.FindAsync(projectId);

                if (project == null)
                {
                    MessageBox.Show("Projekt nicht gefunden.", "Fehler", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return false;
                }

                // Check if another project already has this name
                bool projectExists = await context.Projects.AnyAsync(p => p.Name == newProjectName && p.ProjectId != projectId);

                if (projectExists)
                {
                    MessageBox.Show("Ein Projekt mit diesem Namen existiert bereits. Bitte wählen Sie einen anderen Namen.",
                        "Doppeltes Projekt",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                    return false;
                }

                project.Name = newProjectName;
                context.Projects.Update(project);
                return await context.SaveChangesAsync() > 0;
            }
        }

        public async Task<bool> SoftDeleteProjectAsync(int projectId)
        {
            using (var context = new QuickZeitDbContext())
            {
                var project = await context.Projects.FindAsync(projectId);
                if (project == null)
                {
                    MessageBox.Show("Projekt nicht gefunden.", "Fehler", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return false;
                }

                // Instead of deleting, mark the project as Deleted.
                project.Status = ProjectStatus.Deleted.ToString();
                context.Projects.Update(project);
                return await context.SaveChangesAsync() > 0;
            }
        }

        public async Task<bool> MarkProjectAsCompleteAsync(int projectId)
        {
            using (var context = new QuickZeitDbContext())
            {
                var project = await context.Projects.FindAsync(projectId);
                if (project == null)
                {
                    MessageBox.Show("Projekt nicht gefunden.", "Fehler", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return false;
                }

                // Change the status to Completed.
                project.Status = ProjectStatus.Completed.ToString();
                context.Projects.Update(project);
                return await context.SaveChangesAsync() > 0;
            }
        }

    }
}
