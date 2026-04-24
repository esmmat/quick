using System.Collections.Generic;
using System.Threading.Tasks;
using QuickZeit.Core.Models;

namespace QuickZeit.Core.Services
{
    public interface IUserService
    {
        /// <summary>
        /// Loads all users from the database.
        /// </summary>
        /// <returns>A list of User entities.</returns>
        Task<List<User>> LoadUsersAsync();

        /// <summary>
        /// Deletes the user with the specified userId.
        /// </summary>
        /// <param name="userId">The ID of the user to delete.</param>
        /// <returns>True if deletion succeeded, false otherwise.</returns>
        Task<bool> DeleteUserAsync(int userId);

        /// <summary>
        /// Locks the user by changing their status to "Locked".
        /// </summary>
        /// <param name="userId">The ID of the user to lock.</param>
        /// <returns>True if the operation succeeded, false otherwise.</returns>
        Task<bool> LockUserAsync(int userId);

        /// <summary>
        /// Unlocks the user by changing their status to "Active".
        /// </summary>
        /// <param name="userId">The ID of the user to lock.</param>
        /// <returns>True if the operation succeeded, false otherwise.</returns>
        Task<bool> UnlockUserAsync(int userId);

        /// <summary>
        /// Updates the user profile (name and position).
        /// </summary>
        Task<bool> UpdateUserProfileAsync(int userId, string name, string position);

        /// <summary>
        /// Changes the user's password after verifying the current password.
        /// </summary>
        Task<bool> ChangePasswordAsync(int userId, string currentPassword, string newPassword);

        /// <summary>
        /// Loads user settings for a given user.
        /// </summary>
        /// <param name="userId">The ID of the user whose settings should be loaded.</param>
        /// <returns>UserSettings object if found, otherwise null.</returns>
        Task<UserSettings> LoadUserSettingsAsync(int userId);

        /// <summary>
        /// Updates user settings in the database.
        /// </summary>
        /// <param name="userSettings">The updated UserSettings object.</param>
        /// <returns>True if update was successful, otherwise false.</returns>
        Task<bool> UpdateUserSettingsAsync(UserSettings userSettings);

        /// <summary>
        /// Updates the status of a user.
        /// </summary>
        /// <param name="userId">The ID of the user.</param>
        /// <param name="newStatus">The new status to set.</param>
        /// <returns>True if the update was successful, otherwise false.</returns>
        Task<bool> UpdateUserStatusAsync(int userId, string newStatus);

    }
}
