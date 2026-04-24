using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.EntityFrameworkCore;
using QuickZeit.Core.Data;
using QuickZeit.Core.Enums;
using QuickZeit.Core.Models;

namespace QuickZeit.Core.Services
{
    public class TimeEntryService : ITimeEntryService
    {
        private readonly IUserService userService = new UserService();

        public async Task<bool> SaveTimeEntryAsync(TimeEntry timeEntry)
        {
            using (var context = new QuickZeitDbContext())
            {
                // Check if an entry for the same date and user already exists
                bool exists = await context.TimeEntries
                    .AnyAsync(te => te.UserId == timeEntry.UserId && te.Date.Date == timeEntry.Date.Date);

                if (exists)
                {
                    MessageBox.Show("Sie können nur einen Zeiteintrag pro Tag erstellen.",
                        "Eintrag nicht möglich",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                    return false;
                }

                try
                {
                    context.TimeEntries.Add(timeEntry);
                    await context.SaveChangesAsync();

                    await userService.UpdateUserStatusAsync(timeEntry.UserId, timeEntry.Status);

                    MessageBox.Show("Zeiteintrag erfolgreich gespeichert!", "Erfolg", MessageBoxButton.OK, MessageBoxImage.Information);
                    return true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Fehler beim Speichern: {ex.Message}", "Fehler", MessageBoxButton.OK, MessageBoxImage.Error);
                    return false;
                }
            }
        }

        public async Task<List<TimeEntry>> LoadTimeEntriesByUserIdAsync(int userId, DateTime currentDate)
        {
            using (var context = new QuickZeitDbContext())
            {
                return await context.TimeEntries
                    .Where(te => te.UserId == userId && te.Date.Date == currentDate.Date)
                    .Include(te => te.Project) 
                    .OrderByDescending(te => te.Date)
                    .ToListAsync();
            }
        }

        public async Task<List<TimeEntry>> LoadTimeEntriesByDateRangeAsync(int userId, DateTime? startDate = null, DateTime? endDate = null)
        {
            using (var context = new QuickZeitDbContext())
            {
                // If no dates are provided, default to the first day of the current month until today
                DateTime defaultStartDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
                DateTime defaultEndDate = DateTime.Now;

                DateTime queryStartDate = startDate ?? defaultStartDate;
                DateTime queryEndDate = endDate ?? defaultEndDate;

                return await context.TimeEntries
                    .Where(te => te.UserId == userId && te.Date.Date >= queryStartDate.Date && te.Date.Date <= queryEndDate.Date)
                    .Include(te => te.Project)
                    .OrderByDescending(te => te.Date)
                    .ToListAsync();
            }
        }

        public async Task<bool> DeleteTimeEntryAsync(int timeEntryId)
        {
            using (var context = new QuickZeitDbContext())
            {
                var timeEntry = await context.TimeEntries.FindAsync(timeEntryId);

                if (timeEntry == null)
                {
                    return false;
                }

                context.TimeEntries.Remove(timeEntry);
                return await context.SaveChangesAsync() > 0;
            }
        }

        public async Task<int> GetVacationCountForCurrentYearAsync(int userId)
        {
            using (var context = new QuickZeitDbContext())
            {
                int currentYear = DateTime.Now.Year;

                return await context.TimeEntries
                    .Where(te => te.UserId == userId && te.Status == UserStatus.Vacation.ToString() && te.Date.Year == currentYear)
                    .CountAsync();
            }
        }

        public async Task<List<TimeEntry>> LoadAllTimeEntriesByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            using (var context = new QuickZeitDbContext())
            {
                return await context.TimeEntries
                    .Where(te => te.Date >= startDate && te.Date <= endDate)
                    .Include(te => te.User)  
                    .Include(te => te.Project)
                    .OrderBy(te => te.Date)
                    .ToListAsync();
            }
        }


    }
}
