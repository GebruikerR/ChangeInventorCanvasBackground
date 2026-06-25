using System;
using System.IO;

namespace ChangeBackground.Utilities
{
    public static class LoggingUtility
    {
        private static readonly string LogFilePath = Path.Combine(Path.GetTempPath(), "ChangeInventorCanvasBackground.log");

        public static void Log(string message)
        {
            try
            {
                string logEntry = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}] {message}";
                File.AppendAllText(LogFilePath, logEntry + Environment.NewLine);
            }
            catch (Exception ex)
            {
                // Silently fail if logging fails - don't break the add-in
                System.Diagnostics.Debug.WriteLine($"Logging failed: {ex.Message}");
            }
        }
    }
}
