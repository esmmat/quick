using System.Collections.Generic;
using System.Threading.Tasks;
using QuickZeit.Core.Models;

namespace QuickZeit.Core.Services
{
    public interface IProjectsService
    {
        /// <summary>
        /// Loads all projects associated with the given user.
        /// </summary>
        Task<List<Project>> LoadUserProjectsAsync(int userId);

        /// <summary>
        /// Loads all projects from the database.
        /// </summary>
        /// <returns>A list of all projects.</returns>
        Task<List<Project>> LoadAllProjectsAsync();

        /// <summary>
        /// Creates a new project with the given name and a default status of InProgress.
        /// </summary>
        /// <param name="projectName">The name of the new project.</param>
        /// <returns>True if the project was successfully created, otherwise false.</returns>
        Task<bool> CreateProjectAsync(string projectName);

        /// <summary>
        /// Updates the name of an existing project.
        /// </summary>
        /// <param name="projectId">The ID of the project.</param>
        /// <param name="newProjectName">The new name for the project.</param>
        /// <returns>True if the update was successful, otherwise false.</returns>
        Task<bool> UpdateProjectDetailsAsync(int projectId, string newProjectName);

        /// <summary>
        /// Soft-deletes a project by updating its status to "Deleted".
        /// </summary>
        /// <param name="projectId">The ID of the project to delete.</param>
        /// <returns>True if the project was successfully soft-deleted, otherwise false.</returns>
        Task<bool> SoftDeleteProjectAsync(int projectId);

        /// <summary>
        /// Marks a project as complete by updating its status to "Completed".
        /// </summary>
        /// <param name="projectId">The ID of the project to mark as complete.</param>
        /// <returns>True if the update was successful, otherwise false.</returns>
        Task<bool> MarkProjectAsCompleteAsync(int projectId);
    }
}
