using System;
using System.Collections.Generic;
using QuickZeit.Core.Data;
using QuickZeit.Core.Models;

namespace QuickZeit.Core.Services
{
    public class DatabaseService
    {
        private readonly int _userId;

        
        public DatabaseService(int userId)
        {
            _userId = userId;
        }

        
        public DatabaseService()
        {
            // Prüfe, ob ein Benutzer angemeldet ist
            if (UserSession.CurrentUser != null)
            {
                _userId = UserSession.CurrentUser.UserId;
            }
            else
            {
                throw new InvalidOperationException("Kein Benutzer angemeldet. Bitte zuerst anmelden.");
            }
        }

        public void SaveTimeEntry(TimeEntry entry)
        {
            // Stelle sicher, dass die UserId in der TimeEntry gesetzt ist
            //entry.UserId = _userId;

            //using (var context = new QuickZeitDbContext(_userId))
            //{
            //    var connection = context.CreateConnection();
            //    connection.Open();

            //    using (var command = new SQLiteCommand(connection))
            //    {
            //        command.CommandText = @"
            //        INSERT INTO TimeEntries 
            //        (Date, StartTime, EndTime, BreakDuration, Status, Project, UserId)
            //        VALUES 
            //        (@Date, @StartTime, @EndTime, @BreakDuration, @Status, @Project, @UserId)";
            //        command.Parameters.AddWithValue("@Date", entry.Date.ToString("yyyy-MM-dd"));
            //        command.Parameters.AddWithValue("@StartTime", entry.StartTime.ToString());
            //        command.Parameters.AddWithValue("@EndTime", entry.EndTime.ToString());
            //        command.Parameters.AddWithValue("@BreakDuration", entry.BreakDuration);
            //        command.Parameters.AddWithValue("@Status", entry.Status);
            //        command.Parameters.AddWithValue("@Project", entry.Project ?? "");
            //        command.Parameters.AddWithValue("@UserId", entry.UserId);
            //        command.ExecuteNonQuery();
            //    }
            //}
        }

        public List<TimeEntry> GetTimeEntries(DateTime startDate, DateTime endDate)
        {
            return GetTimeEntries(startDate, endDate, _userId);
        }

        public List<TimeEntry> GetTimeEntries(DateTime startDate, DateTime endDate, int userId)
        {
            var entries = new List<TimeEntry>();

            //using (var context = new QuickZeitDbContext(userId))
            //{
            //    var connection = context.CreateConnection();
            //    connection.Open();

            //    using (var command = new SQLiteCommand(connection))
            //    {
            //        command.CommandText = @"
            //        SELECT * FROM TimeEntries 
            //        WHERE Date BETWEEN @StartDate AND @EndDate
            //        ORDER BY Date DESC";
            //        command.Parameters.AddWithValue("@StartDate", startDate.ToString("yyyy-MM-dd"));
            //        command.Parameters.AddWithValue("@EndDate", endDate.ToString("yyyy-MM-dd"));

            //        using (var reader = command.ExecuteReader())
            //        {
            //            // Überprüfe zuerst die verfügbaren Spalten
            //            var columns = new List<string>();
            //            for (int i = 0; i < reader.FieldCount; i++)
            //            {
            //                columns.Add(reader.GetName(i));
            //            }

            //            while (reader.Read())
            //            {
            //                var entry = new TimeEntry();

            //                // Sicheres Lesen der Spalten
            //                if (columns.Contains("Id"))
            //                    entry.Id = Convert.ToInt32(reader["Id"]);

            //                if (columns.Contains("Date"))
            //                    entry.Date = DateTime.Parse(reader["Date"].ToString());

            //                if (columns.Contains("StartTime"))
            //                    entry.StartTime = TimeSpan.Parse(reader["StartTime"].ToString());

            //                if (columns.Contains("EndTime"))
            //                    entry.EndTime = TimeSpan.Parse(reader["EndTime"].ToString());

            //                if (columns.Contains("BreakDuration"))
            //                    entry.BreakDuration = Convert.ToInt32(reader["BreakDuration"]);

            //                if (columns.Contains("Status"))
            //                    entry.Status = reader["Status"].ToString();

            //                if (columns.Contains("Project"))
            //                    entry.Project = reader["Project"]?.ToString();

            //                // Benutzer-ID setzen
            //                entry.UserId = userId;

            //                if (columns.Contains("CreatedAt") && reader["CreatedAt"] != DBNull.Value)
            //                    entry.CreatedAt = DateTime.Parse(reader["CreatedAt"].ToString());
            //                else
            //                    entry.CreatedAt = DateTime.Now;

            //                entries.Add(entry);
            //            }
            //        }
            //    }
            //}
            return entries;
        }

        public void DeleteTimeEntry(int id)
        {
            //using (var context = new QuickZeitDbContext(_userId))
            //{
            //    var connection = context.CreateConnection();
            //    connection.Open();

            //    using (var command = new SQLiteCommand(connection))
            //    {
            //        command.CommandText = "DELETE FROM TimeEntries WHERE Id = @Id";
            //        command.Parameters.AddWithValue("@Id", id);
            //        command.ExecuteNonQuery();
            //    }
            //}
        }
    }
}