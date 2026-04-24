using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using QuickZeit.Core.Models;

namespace QuickZeit.Core.Services
{
    public interface ITimeEntryService
    {
        /// <summary>
        /// Saves a new time entry for the user.
        /// Ensures no duplicate entry exists for the same date.
        /// </summary>
        Task<bool> SaveTimeEntryAsync(TimeEntry timeEntry);

        /// <summary>
        /// Loads all time entries for a given user.
        /// </summary>
        Task<List<TimeEntry>> LoadTimeEntriesByUserIdAsync(int userId, DateTime currentDate);

        /// <summary>
        /// Loads time entries for a user within a specified date range.
        /// If startDate and endDate are null, it defaults to the current month.
        /// </summary>
        /// <param name="userId">The ID of the user.</param>
        /// <param name="startDate">The start date (optional).</param>
        /// <param name="endDate">The end date (optional).</param>
        /// <returns>List of time entries.</returns>
        Task<List<TimeEntry>> LoadTimeEntriesByDateRangeAsync(int userId, DateTime? startDate = null, DateTime? endDate = null);

        /// <summary>
        /// Deletes a time entry by its ID.
        /// </summary>
        /// <param name="timeEntryId">The ID of the time entry to delete.</param>
        /// <returns>True if deletion was successful, otherwise false.</returns>
        Task<bool> DeleteTimeEntryAsync(int timeEntryId);

        /// <summary>
        /// Gets the number of vacation days taken by a user in the current year.
        /// </summary>
        /// <param name="userId">The ID of the user.</param>
        /// <returns>The number of vacation days.</returns>
        Task<int> GetVacationCountForCurrentYearAsync(int userId);

        /// <summary>
        /// Loads all time entries within a specified date range, regardless of user.
        /// Includes related User and Project details.
        /// </summary>
        /// <param name="startDate">The start date.</param>
        /// <param name="endDate">The end date.</param>
        /// <returns>List of time entries with user and project details.</returns>
        Task<List<TimeEntry>> LoadAllTimeEntriesByDateRangeAsync(DateTime startDate, DateTime endDate);

    }
}
