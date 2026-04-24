using System;
using QuickZeit.Core.Models;

namespace QuickZeit.Core.Services
{
    public interface IExportService
    {
        /// <summary>
        /// Exports time entries for the current user for the current year to an Excel file.
        /// One worksheet is created for each month from January through the current month.
        /// </summary>
        /// <param name="filePath">The file path where the Excel file will be saved.</param>
        /// <param name="userId">The user Id whose report will be exported to excel</param>
        /// <param name="projectId">The project Id whose time entries will be exported to excel</param>
        /// <param name="isAdmin">True if admin is exporting to excel and not user</param>
        void ExportToExcel(string filePath, int? userId = null, int? projectId = null, bool isAdmin = false);
    }
}
