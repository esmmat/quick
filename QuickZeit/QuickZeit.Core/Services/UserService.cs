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
    public class UserService : IUserService
    {
        public async Task<List<User>> LoadUsersAsync()
        {
            using (var context = new QuickZeitDbContext())
            {
                var users = await context.Users
                    .Include(u => u.UserProjects)
                        .ThenInclude(up => up.Project)
                    .ToListAsync();

                return users;
            }
        }

        public async Task<bool> DeleteUserAsync(int userId)
        {
            using (var context = new QuickZeitDbContext())
            {
                var user = await context.Users.FindAsync(userId);
                if (user == null)
                    return false;

                context.Users.Remove(user);
                return await context.SaveChangesAsync() > 0;
            }
        }

        public async Task<bool> LockUserAsync(int userId)
        {
            using (var context = new QuickZeitDbContext())
            {
                var user = await context.Users.FindAsync(userId);
                if (user == null)
                    return false;

                user.Status = UserStatus.Locked.ToString();
                context.Users.Update(user);
                return await context.SaveChangesAsync() > 0;
            }
        }

        public async Task<bool> UnlockUserAsync(int userId)
        {
            using (var context = new QuickZeitDbContext())
            {
                var user = await context.Users.FindAsync(userId);
                if (user == null)
                    return false;

                user.Status = UserStatus.Active.ToString();
                context.Users.Update(user);
                return await context.SaveChangesAsync() > 0;
            }
        }

        public async Task<bool> UpdateUserProfileAsync(int userId, string name, string position)
        {
            using (var context = new QuickZeitDbContext())
            {
                var user = await context.Users.FindAsync(userId);
                if (user == null)
                    return false;

                user.Name = name;
                user.Position = position;
                context.Users.Update(user);

                return await context.SaveChangesAsync() > 0;
            }
        }

        public async Task<bool> ChangePasswordAsync(int userId, string currentPassword, string newPassword)
        {
            using (var context = new QuickZeitDbContext())
            {
                var user = await context.Users.FindAsync(userId);
                if (user == null)
                    return false;

                if (!BCrypt.Net.BCrypt.Verify(currentPassword, user.PasswordHash))
                    return false;

                user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(newPassword);
                context.Users.Update(user);

                return await context.SaveChangesAsync() > 0;
            }
        }

        public async Task<UserSettings> LoadUserSettingsAsync(int userId)
        {
            using (var context = new QuickZeitDbContext())
            {
                return await context.UserSettings
                    .FirstOrDefaultAsync(us => us.UserId == userId);
            }
        }

        public async Task<bool> UpdateUserSettingsAsync(UserSettings userSettings)
        {
            using (var context = new QuickZeitDbContext())
            {
                var existingSettings = await context.UserSettings.FindAsync(userSettings.UserId);

                if (existingSettings == null)
                {
                    return false;
                }

                existingSettings.AvatarName = userSettings.AvatarName;
                existingSettings.WeeklyWorkingHours = userSettings.WeeklyWorkingHours;
                existingSettings.DailyWorkingHours = userSettings.DailyWorkingHours;
                existingSettings.AnnualVacationDays = userSettings.AnnualVacationDays;
                existingSettings.RemainingVacationDays = userSettings.RemainingVacationDays;
                existingSettings.WorkingDays = userSettings.WorkingDays;

                context.UserSettings.Update(existingSettings);
                return await context.SaveChangesAsync() > 0;
            }
        }

        public async Task<bool> UpdateUserStatusAsync(int userId, string newStatus)
        {
            using (var context = new QuickZeitDbContext())
            {
                var user = await context.Users.FindAsync(userId);
                if (user == null)
                    return false;

                user.Status = newStatus;
                context.Users.Update(user);
                return await context.SaveChangesAsync() > 0;
            }
        }


    }
}
