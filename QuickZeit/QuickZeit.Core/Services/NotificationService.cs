using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using QuickZeit.Core.Data;
using QuickZeit.Core.Models;

namespace QuickZeit.Core.Services
{
    public class NotificationService : INotificationService
    {
        /// <summary>
        /// Adds a new notification record.
        /// </summary>
        public async Task<bool> AddNotificationAsync(Notification notification)
        {
            if (notification == null)
                throw new ArgumentNullException(nameof(notification));

            using (var context = new QuickZeitDbContext())
            {
                context.Notifications.Add(notification);
                return await context.SaveChangesAsync() > 0;
            }
        }

        /// <summary>
        /// Marks the notification with the given ID as read.
        /// </summary>
        public async Task<bool> MarkNotificationAsReadAsync(int notificationId)
        {
            using (var context = new QuickZeitDbContext())
            {
                var notification = await context.Notifications.FindAsync(notificationId);
                if (notification == null)
                    return false;

                notification.IsRead = true;
                context.Notifications.Update(notification);
                return await context.SaveChangesAsync() > 0;
            }
        }

        /// <summary>
        /// Retrieves notifications for the specified user.
        /// If onlyUnread is true, only returns notifications that are not read.
        /// </summary>
        public async Task<List<Notification>> GetNotificationsForUserAsync(int userId, bool onlyUnread = false)
        {
            using (var context = new QuickZeitDbContext())
            {
                IQueryable<Notification> query = context.Notifications.Where(n => n.UserId == userId);
                if (onlyUnread)
                {
                    query = query.Where(n => !n.IsRead);
                }
                return await query.OrderByDescending(n => n.CreatedAt).ToListAsync();
            }
        }

        /// <summary>
        /// Deletes the notification with the given ID.
        /// </summary>
        public async Task<bool> DeleteNotificationAsync(int notificationId)
        {
            using (var context = new QuickZeitDbContext())
            {
                var notification = await context.Notifications.FindAsync(notificationId);
                if (notification == null)
                    return false;
                context.Notifications.Remove(notification);
                return await context.SaveChangesAsync() > 0;
            }
        }

        public async Task<List<Notification>> GetAllUnreadNotificationsAsync()
        {
            using (var context = new QuickZeitDbContext())
            {
                return await context.Notifications
                    .Include(n => n.User)
                    .Include(n => n.Project)
                    .Where(n => !n.IsRead)
                    .OrderByDescending(n => n.CreatedAt)
                    .ToListAsync();
            }
        }
    }
}
