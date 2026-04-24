using System.Collections.Generic;
using System.Threading.Tasks;
using QuickZeit.Core.Models;

namespace QuickZeit.Core.Services
{
    public interface INotificationService
    {
        /// <summary>
        /// Adds a new notification to the database.
        /// </summary>
        /// <param name="notification">The notification to add.</param>
        /// <returns>True if added successfully, otherwise false.</returns>
        Task<bool> AddNotificationAsync(Notification notification);

        /// <summary>
        /// Marks a notification as read.
        /// </summary>
        /// <param name="notificationId">The ID of the notification.</param>
        /// <returns>True if update succeeded, otherwise false.</returns>
        Task<bool> MarkNotificationAsReadAsync(int notificationId);

        /// <summary>
        /// Retrieves notifications for a given user.
        /// </summary>
        /// <param name="userId">The user's ID.</param>
        /// <param name="onlyUnread">If true, returns only unread notifications.</param>
        /// <returns>A list of notifications.</returns>
        Task<List<Notification>> GetNotificationsForUserAsync(int userId, bool onlyUnread = false);

        /// <summary>
        /// Deletes a notification.
        /// </summary>
        /// <param name="notificationId">The ID of the notification to delete.</param>
        /// <returns>True if deletion succeeded, otherwise false.</returns>
        Task<bool> DeleteNotificationAsync(int notificationId);

        /// <summary>
        /// Retrieves all unread notifications for all users.
        /// </summary>
        Task<List<Notification>> GetAllUnreadNotificationsAsync();
    }
}
