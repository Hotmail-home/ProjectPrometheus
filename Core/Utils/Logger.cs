using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace ProjectPrometheus.Core.Utils
{
    /// <summary>
    /// Provides logging functionality for the application.
    /// </summary>
    public static class Logger
    {
        private static readonly object _lockObject = new object();
        private static readonly string _logPath;
        private static readonly StringBuilder _logBuffer;
        private static readonly int _maxBufferSize = 10000;

        static Logger()
        {
            _logPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "logs");
            _logBuffer = new StringBuilder();
            
            // Ensure log directory exists
            Directory.CreateDirectory(_logPath);
        }

        /// <summary>
        /// Logs a message with Info level.
        /// </summary>
        /// <param name="message">The message to log.</param>
        public static void Log(string message)
        {
            Log(message, LogLevel.Info);
        }

        /// <summary>
        /// Logs a message with the specified level.
        /// </summary>
        /// <param name="message">The message to log.</param>
        /// <param name="level">The log level.</param>
        public static void Log(string message, LogLevel level)
        {
            if (string.IsNullOrWhiteSpace(message))
                return;

            lock (_lockObject)
            {
                try
                {
                    string timestamp = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss.fff");
                    string logEntry = $"[{timestamp}] [{level}] {message}";

                    // Add to buffer
                    _logBuffer.AppendLine(logEntry);

                    // Check if buffer should be flushed
                    if (_logBuffer.Length > _maxBufferSize)
                    {
                        FlushBuffer();
                    }

                    // Also write to console for debugging
                    Console.WriteLine(logEntry);

                    // Write error and warning messages to file immediately
                    if (level == LogLevel.Error || level == LogLevel.Warning)
                    {
                        WriteToFile(logEntry);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error in logger: {ex.Message}");
                }
            }
        }

        /// <summary>
        /// Logs an error message.
        /// </summary>
        /// <param name="message">The error message.</param>
        public static void LogError(string message)
        {
            Log(message, LogLevel.Error);
        }

        /// <summary>
        /// Logs a warning message.
        /// </summary>
        /// <param name="message">The warning message.</param>
        public static void LogWarning(string message)
        {
            Log(message, LogLevel.Warning);
        }

        /// <summary>
        /// Logs a debug message.
        /// </summary>
        /// <param name="message">The debug message.</param>
        public static void LogDebug(string message)
        {
            Log(message, LogLevel.Debug);
        }

        /// <summary>
        /// Logs an exception.
        /// </summary>
        /// <param name="ex">The exception to log.</param>
        /// <param name="message">Additional message.</param>
        public static void LogException(Exception ex, string message = "")
        {
            string fullMessage = string.IsNullOrEmpty(message) ? ex.Message : $"{message}: {ex.Message}";
            Log(fullMessage, LogLevel.Error);
            
            // Log stack trace for errors
            Log($"Stack Trace: {ex.StackTrace}", LogLevel.Error);
        }

        /// <summary>
        /// Flushes the log buffer to file.
        /// </summary>
        public static void Flush()
        {
            lock (_lockObject)
            {
                FlushBuffer();
            }
        }

        /// <summary>
        /// Gets the current log buffer content.
        /// </summary>
        /// <returns>The log buffer content.</returns>
        public static string GetLogBuffer()
        {
            lock (_lockObject)
            {
                return _logBuffer.ToString();
            }
        }

        /// <summary>
        /// Clears the log buffer.
        /// </summary>
        public static void ClearBuffer()
        {
            lock (_lockObject)
            {
                _logBuffer.Clear();
            }
        }

        /// <summary>
        /// Gets log file paths for the last N days.
        /// </summary>
        /// <param name="days">Number of days to get logs for.</param>
        /// <returns>List of log file paths.</returns>
        public static List<string> GetLogFiles(int days = 7)
        {
            var logFiles = new List<string>();
            
            try
            {
                for (int i = 0; i < days; i++)
                {
                    DateTime date = DateTime.UtcNow.AddDays(-i);
                    string fileName = $"log_{date:yyyy-MM-dd}.txt";
                    string filePath = Path.Combine(_logPath, fileName);
                    
                    if (File.Exists(filePath))
                    {
                        logFiles.Add(filePath);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting log files: {ex.Message}");
            }

            return logFiles;
        }

        /// <summary>
        /// Archives old log files.
        /// </summary>
        /// <param name="daysToKeep">Number of days to keep logs.</param>
        public static void ArchiveOldLogs(int daysToKeep = 30)
        {
            try
            {
                var logFiles = Directory.GetFiles(_logPath, "log_*.txt");
                DateTime cutoffDate = DateTime.UtcNow.AddDays(-daysToKeep);

                foreach (string logFile in logFiles)
                {
                    FileInfo fileInfo = new FileInfo(logFile);
                    if (fileInfo.CreationTimeUtc < cutoffDate)
                    {
                        string archivePath = Path.Combine(_logPath, "archive");
                        Directory.CreateDirectory(archivePath);
                        
                        string archiveFile = Path.Combine(archivePath, fileInfo.Name);
                        File.Move(logFile, archiveFile);
                        
                        Log($"Archived log file: {fileInfo.Name}");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error archiving logs: {ex.Message}");
            }
        }

        /// <summary>
        /// Flushes the buffer to file.
        /// </summary>
        private static void FlushBuffer()
        {
            if (_logBuffer.Length == 0)
                return;

            try
            {
                string fileName = $"log_{DateTime.UtcNow:yyyy-MM-dd}.txt";
                string filePath = Path.Combine(_logPath, fileName);
                
                WriteToFile(_logBuffer.ToString(), filePath);
                _logBuffer.Clear();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error flushing log buffer: {ex.Message}");
            }
        }

        /// <summary>
        /// Writes content to log file.
        /// </summary>
        /// <param name="content">The content to write.</param>
        /// <param name="filePath">The file path (optional).</param>
        private static void WriteToFile(string content, string? filePath = null)
        {
            try
            {
                filePath ??= Path.Combine(_logPath, $"log_{DateTime.UtcNow:yyyy-MM-dd}.txt");
                
                File.AppendAllText(filePath, content + Environment.NewLine);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error writing to log file: {ex.Message}");
            }
        }
    }

    /// <summary>
    /// Log levels enumeration.
    /// </summary>
    public enum LogLevel
    {
        Debug = 0,
        Info = 1,
        Warning = 2,
        Error = 3,
        Critical = 4
    }
}