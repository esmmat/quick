using System.Collections.Generic;
using System.Threading.Tasks;
using QuickZeit.Core.Models;

namespace QuickZeit.Core.Services
{
    public interface IAuthService
    {
        /// <summary>
        /// Registers a new user. If the email already exists, registration fails.
        /// </summary>
        Task<bool> RegisterUserAsync(string email, string name, string password, string position = null, List<Project> projects = null);

        /// <summary>
        /// Authenticates the user by verifying the provided password.
        /// </summary>
        Task<User> AuthenticateAsync(string email, string password);

        /// <summary>
        /// Resets the user's password to the new password provided.
        /// </summary>
        Task<bool> ResetPasswordAsync(string email, string newPassword);

        /// <summary>
        /// Checks if a user with the given email exists.
        /// </summary>
        Task<bool> UserExistsAsync(string email);

        /// <summary>
        /// Retrieves a user by their email address.
        /// </summary>
        Task<User> GetUserByEmailAsync(string email);

        /// <summary>
        /// Updates the user's profile (name and position).
        /// </summary>
        Task<bool> UpdateUserProfileAsync(User user, List<Project> projects);

        /// <summary>
        /// Verifies the user's current password.
        /// </summary>
        Task<bool> VerifyPasswordAsync(int userId, string password);

        /// <summary>
        /// Changes the user's password after verifying the current password.
        /// </summary>
        Task<bool> ChangePasswordAsync(int userId, string currentPassword, string newPassword);

        /// <summary>
        /// Saves (or updates) the user's avatar in the UserSettings.
        /// </summary>
        Task<bool> SaveUserAvatarAsync(int userId, string avatarName);

        /// <summary>
        /// Retrieves the user's avatar name.
        /// </summary>
        Task<string> GetUserAvatarAsync(int userId);
    }
}
