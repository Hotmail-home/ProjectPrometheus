using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using ProjectPrometheus.Core.Data.Managers;
using ProjectPrometheus.Core.Utils;
using ProjectPrometheus.UI.MainForm;

namespace ProjectPrometheus
{
    /// <summary>
    /// Main entry point for Project Prometheus - UIFT v3.0
    /// </summary>
    internal static class Program
    {
        private static DataManager? _dataManager;
        private static string? _dataPath;

        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            try
            {
                // Initialize logging
                Logger.Log($"Starting {Constants.APP_NAME} v{Constants.APP_VERSION}");
                Logger.Log($"UIFT Version: {Constants.UIFT_VERSION}");
                Logger.Log($"Framework: .NET Framework 4.8.1");
                Logger.Log($"Language: C# 9");
                Logger.Log($"Platform: Windows Forms");

                // Initialize application
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Application.SetHighDpiMode(HighDpiMode.SystemAware);

                // Set up data path
                _dataPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
                Directory.CreateDirectory(_dataPath);

                // Initialize data manager
                InitializeDataManager();

                // Set up exception handling
                Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
                Application.ThreadException += Application_ThreadException;
                AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;

                // Start the main form
                Logger.Log("Starting main application window");
                
                var mainForm = new MainForm(_dataManager!);
                Application.Run(mainForm);

                Logger.Log("Application shutdown completed successfully");
            }
            catch (Exception ex)
            {
                Logger.LogException(ex, "Fatal error in application startup");
                
                // Show error message to user
                MessageBox.Show(
                    $"A fatal error occurred during application startup:\n\n{ex.Message}\n\nPlease check the log files for more details.",
                    $"{Constants.APP_NAME} - Startup Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                // Cleanup
                try
                {
                    Logger.Flush();
                    _dataManager?.SaveAll();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error during cleanup: {ex.Message}");
                }
            }
        }

        /// <summary>
        /// Initializes the data manager.
        /// </summary>
        private static void InitializeDataManager()
        {
            try
            {
                Logger.Log("Initializing data manager...");
                
                _dataManager = new DataManager(_dataPath);
                _dataManager.LoadAll();
                
                Logger.Log($"Data manager initialized successfully");
                Logger.Log($"Loaded {_dataManager.GetDocumentCount()} documents");
                Logger.Log($"Total particles: {_dataManager.GetTotalParticleCount()}");
                Logger.Log($"Available cultures: {string.Join(", ", _dataManager.GetAvailableCultures())}");
            }
            catch (Exception ex)
            {
                Logger.LogException(ex, "Error initializing data manager");
                throw;
            }
        }

        /// <summary>
        /// Handles thread exceptions.
        /// </summary>
        private static void Application_ThreadException(object sender, System.Threading.ThreadExceptionEventArgs e)
        {
            Logger.LogException(e.Exception, "Unhandled thread exception");
            
            MessageBox.Show(
                $"An unhandled exception occurred:\n\n{e.Exception.Message}\n\nThe application will continue running, but please check the log files for more details.",
                $"{Constants.APP_NAME} - Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }

        /// <summary>
        /// Handles unhandled exceptions.
        /// </summary>
        private static void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            if (e.ExceptionObject is Exception ex)
            {
                Logger.LogException(ex, "Unhandled domain exception");
                
                if (e.IsTerminating)
                {
                    Logger.Log("Application is terminating due to unhandled exception");
                    
                    MessageBox.Show(
                        $"A critical error occurred and the application must terminate:\n\n{ex.Message}\n\nPlease check the log files for more details.",
                        $"{Constants.APP_NAME} - Critical Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        /// <summary>
        /// Gets the data manager instance.
        /// </summary>
        public static DataManager? DataManager => _dataManager;

        /// <summary>
        /// Gets the data path.
        /// </summary>
        public static string DataPath => _dataPath ?? throw new InvalidOperationException("Data path not initialized");
    }
}