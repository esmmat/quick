using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using ClosedXML.Excel;
using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.Office2016.Excel;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.EntityFrameworkCore;
using QuickZeit.Core.Data;
using QuickZeit.Core.Enums;
using QuickZeit.Core.Models;

namespace QuickZeit.Core.Services
{
    public class ExportService : IExportService
    {
        private void setHeaderCell(IXLWorksheet sheet, int row, int col, XLColor backgroundColor, string value = null)
        {
            var cell = sheet.Cell(row, col);
            if(value != null) cell.Value = value;
            cell.Style.Font.Bold = true;
            cell.Style.Fill.BackgroundColor = backgroundColor;
            cell.Style.Font.FontColor = XLColor.White;
            cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
        }

        private void setTableBorder(IXLWorksheet sheet, int rowStart, int rowEnd, int colStart, int colEnd)
        {
            for(int i = rowStart; i <= rowEnd; i++)
            {
                for(int j = colStart; j <= colEnd; j++)
                {
                    var cell = sheet.Cell(i, j);
                    cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                }
            }
        }

        public void ExportToExcel(string filePath, int? userId = null, int? projectId = null, bool isAdmin = false)
        {
            if (UserSession.CurrentUser == null) return;

            using (var context = new QuickZeitDbContext())
            {
                int currentUserId = userId == null ? (UserSession.CurrentUser?.UserId ?? 0) : (userId ?? 0);
                int currentYear = DateTime.Today.Year;
                var timeEntries = context.TimeEntries
                    .Include(te => te.Project)
                    .Where(te => te.UserId == currentUserId && te.Date.Year == currentYear)
                    .ToList();
                if(projectId != null && projectId != 0) timeEntries = timeEntries.Where(s => s.ProjectId == projectId).ToList();

                var userSettings = context.UserSettings.FirstOrDefaultAsync(us => us.UserId == currentUserId)?.Result;

                using (var workbook = new XLWorkbook())
                {
                    int currentMonth = DateTime.Today.Month;

                    for (int month = 1; month <= currentMonth; month++)
                    {
                        string monthName = new DateTime(currentYear, month, 1)
                                            .ToString("MMMM", CultureInfo.InvariantCulture);
                        var worksheet = workbook.Worksheets.Add(monthName);

                        var monthEntries = timeEntries
                            .Where(te => te.Date.Month == month)
                            .OrderBy(te => te.Date)
                            .ThenBy(te => te.StartTime)
                            .ToList();

                        worksheet.Cell(1, 1).Value = "Arbeitszeiten";
                        worksheet.Cell(1, 1).Style.Font.Bold = true;
                        worksheet.Cell(1, 1).Style.Font.Underline = XLFontUnderlineValues.Single;

                        worksheet.Cell(3, 1).Value = "Monat:";
                        worksheet.Cell(3, 2).Value = new DateTime(currentYear, month, 1).ToString("MMM yyyy");

                        worksheet.Cell(4, 1).Value = "Name:";
                        if (isAdmin)
                            worksheet.Cell(4, 2).Value = context.Users.FirstOrDefault(s => s.UserId == userId).Name;
                        else
                            worksheet.Cell(4, 2).Value = UserSession.CurrentUser?.Name;

                        worksheet.Cell(3, 4).Value = "Urlaub:";
                        worksheet.Cell(3, 5).Value = monthEntries.Where(s => s.Status == UserStatus.Vacation.ToString()).Count();
                        worksheet.Cell(3, 6).Value = "Tage";

                        worksheet.Cell(4, 4).Value = "Krank:";
                        worksheet.Cell(4, 5).Value = monthEntries.Where(s => s.Status == UserStatus.Sick.ToString()).Count();
                        worksheet.Cell(4, 6).Value = "Tage";

                        worksheet.Cell(5, 4).Value = "Homeoffice:";
                        worksheet.Cell(5, 5).Value = monthEntries.Where(s => s.Status == UserStatus.Homeoffice.ToString()).Count();
                        worksheet.Cell(5, 6).Value = "Tage";

                        worksheet.Cell(6, 4).Value = "Feiertag:";
                        worksheet.Cell(6, 5).Value = 0;
                        worksheet.Cell(6, 6).Value = "Tage";

                        worksheet.Cell(8, 2).Value = "Ist Arbeit";
                        worksheet.Cell(8, 3).Value = monthEntries.Sum(s => s.WorkingHours);
                        worksheet.Cell(8, 4).Value = "Stunden";

                        worksheet.Cell(9, 2).Value = "Soll Arbeitszeit";
                        worksheet.Cell(9, 3).Value = userSettings.DailyWorkingHours * monthEntries.Count;
                        worksheet.Cell(9, 4).Value = "Stunden";

                        worksheet.Cell(10, 2).Value = "Überstunden";
                        worksheet.Cell(10, 3).Value = monthEntries.Sum(s => s.WorkingHours) - (userSettings.DailyWorkingHours * monthEntries.Count);
                        worksheet.Cell(10, 4).Value = "Stunden";

                        worksheet.Cell(12, 1).Value = "Projektarbeitszeiten";
                        worksheet.Cell(12, 1).Style.Font.Bold = true;
                        worksheet.Cell(12, 1).Style.Font.Underline = XLFontUnderlineValues.Single;

                        worksheet.Cell(14, 2).Value = "Monatssumme:";
                        worksheet.Cell(14, 2).Style.Font.Bold = true;
                        worksheet.Cell(14, 6).Value = "0.00 Std.";
                        worksheet.Cell(14, 6).Style.Font.Bold = true;

                        var headers = new[] { "Datum", "Von", "Bis", "Pause", "Ist", "Soll", "Soll noch", "Überstd.", "Projekt", "Bemerkungen", "U/K/F/H", "Tage", "Meldung" };
                        if(isAdmin)
                            headers = new[] { "Datum", "Pause", "Ist", "Soll", "Soll noch", "Überstd.", "Projekt", "Bemerkungen", "U/K/F/H", "Tage", "Meldung" };

                        for (int col = 0; col < headers.Length; col++)
                        {
                            var cell = worksheet.Cell(16, col + 2);
                            cell.Value = headers[col];
                            cell.Style.Font.Bold = true;
                            cell.Style.Fill.BackgroundColor = XLColor.Black;
                            cell.Style.Font.FontColor = XLColor.White;
                            cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                        }

                        int row = 17;
                        foreach (var entry in monthEntries)
                        {
                            if (!isAdmin)
                            {
                                worksheet.Cell(row, 2).Value = entry.Date.ToString("dd/MM/yyyy, dddd");
                                worksheet.Cell(row, 3).Value = entry.StartTime.ToString(@"hh\:mm");
                                worksheet.Cell(row, 4).Value = entry.EndTime.ToString(@"hh\:mm");
                                worksheet.Cell(row, 5).Value = entry.BreakDuration;
                                worksheet.Cell(row, 6).Value = entry.WorkingHours;
                                worksheet.Cell(row, 7).Value = userSettings.DailyWorkingHours;
                                worksheet.Cell(row, 8).Value = userSettings.DailyWorkingHours - entry.WorkingHours;
                                worksheet.Cell(row, 9).Value = entry.WorkingHours - userSettings.DailyWorkingHours;
                                worksheet.Cell(row, 10).Value = entry.Project != null ? entry.Project.Name : string.Empty;
                                worksheet.Cell(row, 11).Value = entry.Comments;
                                worksheet.Cell(row, 12).Value = entry.Status;
                                worksheet.Cell(row, 13).Value = "";
                                worksheet.Cell(row, 14).Value = "";
                                for (int col = 2; col <= 14; col++)
                                {
                                    worksheet.Cell(row, col).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                                }
                            }
                            else
                            {
                                worksheet.Cell(row, 2).Value = entry.Date.ToString("dd/MM/yyyy, dddd");
                                worksheet.Cell(row, 3).Value = entry.BreakDuration;
                                worksheet.Cell(row, 4).Value = entry.WorkingHours;
                                worksheet.Cell(row, 5).Value = userSettings.DailyWorkingHours;
                                worksheet.Cell(row, 6).Value = userSettings.DailyWorkingHours - entry.WorkingHours;
                                worksheet.Cell(row, 7).Value = entry.WorkingHours - userSettings.DailyWorkingHours;
                                worksheet.Cell(row, 8).Value = entry.Project != null ? entry.Project.Name : string.Empty;
                                worksheet.Cell(row, 9).Value = entry.Comments;
                                worksheet.Cell(row, 10).Value = entry.Status;
                                worksheet.Cell(row, 11).Value = "";
                                worksheet.Cell(row, 12).Value = "";
                                for (int col = 2; col <= 12; col++)
                                {
                                    worksheet.Cell(row, col).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                                }
                            }
                            row++;
                        }

                        worksheet.Columns().AdjustToContents();
                    }

                    var summaryWorksheet = workbook.Worksheets.Add("Zusammenfassung");

                    summaryWorksheet.Cell(1, 2).Value = "Ist";
                    summaryWorksheet.Cell(1, 3).Value = "Soll";
                    summaryWorksheet.Cell(1, 4).Value = "Überstunden";
                    summaryWorksheet.Cell(1, 5).Value = "Urlaubstage";
                    summaryWorksheet.Cell(1, 6).Value = "Krankheitstage";
                    summaryWorksheet.Cell(1, 7).Value = "Feiertage";
                    summaryWorksheet.Cell(1, 8).Value = "Homeoffice";

                    for (int col = 1; col <= 8; col++)
                    {
                        setHeaderCell(summaryWorksheet, 1, col, XLColor.DarkGray);
                    }

                    setHeaderCell(summaryWorksheet, 2, 1, XLColor.Black, "Vorjahr");

                    for (int month = 1; month <= currentMonth; month++)
                    {
                        string monthName = new DateTime(currentYear, month, 1)
                                            .ToString("MMMM", CultureInfo.InvariantCulture);

                        setHeaderCell(summaryWorksheet, month + 2, 1, XLColor.DarkGray, monthName);

                        var monthEntries = timeEntries
                            .Where(te => te.Date.Month == month)
                            .OrderBy(te => te.Date)
                            .ThenBy(te => te.StartTime)
                            .ToList();

                        summaryWorksheet.Cell(month + 2, 2).Value = monthEntries.Sum(s => s.WorkingHours);
                        summaryWorksheet.Cell(month + 2, 3).Value = userSettings.DailyWorkingHours * monthEntries.Count;
                        summaryWorksheet.Cell(month + 2, 4).Value = (userSettings.DailyWorkingHours * monthEntries.Count) - monthEntries.Sum(s => s.WorkingHours);
                        summaryWorksheet.Cell(month + 2, 5).Value = monthEntries.Where(s => s.Status == UserStatus.Vacation.ToString()).Count();
                        summaryWorksheet.Cell(month + 2, 6).Value = monthEntries.Where(s => s.Status == UserStatus.Sick.ToString()).Count();
                        summaryWorksheet.Cell(month + 2, 7).Value = 0;
                        summaryWorksheet.Cell(month + 2, 8).Value = monthEntries.Where(s => s.Status == UserStatus.Homeoffice.ToString()).Count();
                    }

                    setHeaderCell(summaryWorksheet, currentMonth + 3, 1, XLColor.Black, "Jahr");
                    setHeaderCell(summaryWorksheet, currentMonth + 4, 1, XLColor.Black, "Gesamt");

                    setHeaderCell(summaryWorksheet, currentMonth + 6, 1, XLColor.Black, "Urlaub:");
                    setHeaderCell(summaryWorksheet, currentMonth + 6, 2, XLColor.DarkGray, "Alt");
                    setHeaderCell(summaryWorksheet, currentMonth + 6, 3, XLColor.DarkGray, "Neu");
                    setHeaderCell(summaryWorksheet, currentMonth + 6, 4, XLColor.DarkGray, "Rest");

                    setHeaderCell(summaryWorksheet, currentMonth + 9, 1, XLColor.Black, "Name");
                    if (isAdmin)
                        summaryWorksheet.Cell(currentMonth + 9, 2).Value = context.Users.FirstOrDefault(s => s.UserId == userId).Name;
                    else
                        summaryWorksheet.Cell(currentMonth + 9, 2).Value = UserSession.CurrentUser?.Name;
                    setHeaderCell(summaryWorksheet, currentMonth + 10, 1, XLColor.Black, "Jahr:");
                    summaryWorksheet.Cell(currentMonth + 10, 2).Value = currentYear;
                    setHeaderCell(summaryWorksheet, currentMonth + 11, 1, XLColor.Black, "Std/Tag:");
                    summaryWorksheet.Cell(currentMonth + 11, 2).Value = userSettings?.DailyWorkingHours ?? 8;

                    setTableBorder(summaryWorksheet, 1, currentMonth + 4, 1, 8);

                    summaryWorksheet.Columns().AdjustToContents();

                    workbook.SaveAs(filePath);
                }
            }
        }
    }
}
