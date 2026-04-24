using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using QuickZeit.Core.Data;
using QuickZeit.Core.Enums;
using QuickZeit.Core.Models;

namespace QuickZeit.Core.Services
{
    public class AuthService : IAuthService
    {
        /// <summary>
        /// Registers a new user. If the email already exists, registration fails.
        /// After creating the user, sets a default avatar.
        /// </summary>
        public async Task<bool> RegisterUserAsync(string email, string name, string password, string position = null, List<Project> projects = null)
        {
            using (var context = new QuickZeitDbContext())
            {
                // Check if user already exists
                if (await context.Users.AnyAsync(u => u.Email == email))
                    return false;

                int? creatorId = UserSession.CurrentUser?.UserId;
                if (creatorId == null || creatorId == 0)
                    return false;

                var user = new User
                {
                    Email = email,
                    Name = name,
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
                    Position = position,
                    Role = "employee",
                    Status = UserStatus.Active.ToString(),
                    CreatedBy = creatorId
                };

                context.Users.Add(user);
                await context.SaveChangesAsync();

                // Set default avatar for the new user
                await SaveUserAvatarAsync(user.UserId, "prof.jpg");

                if (projects != null && projects.Count > 0)
                {
                    foreach (var projectId in projects)
                    {
                        var userProject = new UserProject
                        {
                            UserId = user.UserId,
                            ProjectId = projectId.ProjectId
                        };
                        context.UserProjects.Add(userProject);
                    }
                    await context.SaveChangesAsync();
                }

                return true;
            }
        }

        /// <summary>
        /// Authenticates the user by verifying the provided password.
        /// On success, logs in the user via the UserSession mechanism.
        /// </summary>
        public async Task<User> AuthenticateAsync(string email, string password)
        {
            using (var context = new QuickZeitDbContext())
            {
                var user = await context.Users.FirstOrDefaultAsync(u => u.Email == email && u.Status != UserStatus.Locked.ToString());
                if (user != null && BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
                {
                    UserSession.Login(user);
                    return user;
                }
                return null;
            }
        }

        /// <summary>
        /// Resets the user's password (if the user exists) to the new password provided.
        /// </summary>
        public async Task<bool> ResetPasswordAsync(string email, string newPassword)
        {
            using (var context = new QuickZeitDbContext())
            {
                var user = await context.Users.FirstOrDefaultAsync(u => u.Email == email);
                if (user == null)
                    return false;

                user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(newPassword);
                context.Users.Update(user);
                return await context.SaveChangesAsync() > 0;
            }
        }

        /// <summary>
        /// Checks if a user with the given email exists.
        /// </summary>
        public async Task<bool> UserExistsAsync(string email)
        {
            using (var context = new QuickZeitDbContext())
            {
                return await context.Users.AnyAsync(u => u.Email == email);
            }
        }

        /// <summary>
        /// Retrieves a user by their email address.
        /// </summary>
        public async Task<User> GetUserByEmailAsync(string email)
        {
            using (var context = new QuickZeitDbContext())
            {
                return await context.Users.FirstOrDefaultAsync(u => u.Email == email);
            }
        }

        /// <summary>
        /// Updates the user's profile (name and position).
        /// </summary>
        public async Task<bool> UpdateUserProfileAsync(User user, List<Project> projects)
        {
            using (var context = new QuickZeitDbContext())
            {
                var userInDb = await context.Users.FindAsync(user.UserId);
                if (userInDb == null)
                    return false;

                userInDb.Name = user.Name;
                userInDb.Position = user.Position;

                // Remove all existing UserProjects for this user
                var existingUserProjects = context.UserProjects.Where(up => up.UserId == user.UserId);
                context.UserProjects.RemoveRange(existingUserProjects);

                // Add new project associations from the provided list (if any)
                if (projects != null && projects.Any())
                {
                    foreach (var projectId in projects)
                    {
                        context.UserProjects.Add(new UserProject
                        {
                            UserId = user.UserId,
                            ProjectId = projectId.ProjectId
                        });
                    }
                }

                return await context.SaveChangesAsync() > 0;
            }
        }

        /// <summary>
        /// Verifies the user's current password.
        /// </summary>
        public async Task<bool> VerifyPasswordAsync(int userId, string password)
        {
            using (var context = new QuickZeitDbContext())
            {
                var user = await context.Users.FindAsync(userId);
                if (user == null)
                    return false;
                return BCrypt.Net.BCrypt.Verify(password, user.PasswordHash);
            }
        }

        /// <summary>
        /// Changes the user's password after verifying the current password.
        /// </summary>
        public async Task<bool> ChangePasswordAsync(int userId, string currentPassword, string newPassword)
        {
            if (!await VerifyPasswordAsync(userId, currentPassword))
                return false;

            using (var context = new QuickZeitDbContext())
            {
                var user = await context.Users.FindAsync(userId);
                if (user == null)
                    return false;

                user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(newPassword);
                context.Users.Update(user);
                return await context.SaveChangesAsync() > 0;
            }
        }

        /// <summary>
        /// Saves (or updates) the user's avatar in the UserSettings table.
        /// Assumes that QuickZeitDbContext has a DbSet&lt;UserSettings&gt;.
        /// </summary>
        public async Task<bool> SaveUserAvatarAsync(int userId, string avatarName)
        {
            using (var context = new QuickZeitDbContext())
            {
                var settings = await context.UserSettings.FindAsync(userId);
                if (settings != null)
                {
                    settings.AvatarName = avatarName;
                    context.UserSettings.Update(settings);
                }
                else
                {
                    settings = new UserSettings
                    {
                        UserId = userId,
                        AvatarName = avatarName,
                        Theme = null
                    };
                    context.UserSettings.Add(settings);
                }
                return await context.SaveChangesAsync() > 0;
            }
        }

        /// <summary>
        /// Retrieves the user's avatar name from the UserSettings table.
        /// Returns a default value ("prof.jpg") if no entry exists.
        /// </summary>
        public async Task<string> GetUserAvatarAsync(int userId)
        {
            using (var context = new QuickZeitDbContext())
            {
                var settings = await context.UserSettings.FindAsync(userId);
                return settings != null ? settings.AvatarName : "prof.jpg";
            }
        }
    }
}
