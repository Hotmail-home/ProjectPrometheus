using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Windows.Forms;
using ProjectPrometheus.Core.Data.Managers;
using ProjectPrometheus.Core.Utils;
using ProjectPrometheus.UI.Controls;

namespace ProjectPrometheus.UI.MainForm
{
    /// <summary>
    /// Main application form for Project Prometheus.
    /// </summary>
    public partial class MainForm : Form
    {
        private readonly DataManager _dataManager;
        private readonly TabControl _tabControl;
        private readonly TrainingControl _trainingControl;
        private readonly TestingControl _testingControl;
        private readonly AnalyticsControl _analyticsControl;
        private readonly SettingsControl _settingsControl;
        private readonly LoggerControl _loggerControl;
        private readonly StatusStrip _statusStrip;
        private readonly ToolStripStatusLabel _statusLabel;
        private readonly ToolStripProgressBar _progressBar;
        private readonly Timer _autoSaveTimer;

        public MainForm(DataManager dataManager)
        {
            _dataManager = dataManager ?? throw new ArgumentNullException(nameof(dataManager));
            
            InitializeComponent();
            SetupUI();
            SetupEventHandlers();
            SetupAutoSave();
            
            Logger.Log("Main form initialized successfully");
        }

        /// <summary>
        /// Initializes the form components.
        /// </summary>
        private void InitializeComponent()
        {
            this.Text = Constants.UIText.APP_TITLE;
            this.Size = new Size(1200, 800);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Icon = SystemIcons.Application;
            this.MinimumSize = new Size(800, 600);
            
            // Set up form properties
            this.KeyPreview = true;
            this.IsMdiContainer = false;
        }

        /// <summary>
        /// Sets up the user interface.
        /// </summary>
        private void SetupUI()
        {
            // Create main table layout panel
            var mainPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 2,
                ColumnCount = 1,
                RowStyles = 
                {
                    new RowStyle(SizeType.Percent, 100),
                    new RowStyle(SizeType.AutoSize)
                }
            };
            this.Controls.Add(mainPanel);

            // Create tab control
            _tabControl = new TabControl
            {
                Dock = DockStyle.Fill,
                Appearance = TabAppearance.FlatButtons,
                ItemSize = new Size(120, 30),
                Font = new Font("Segoe UI", 9F, FontStyle.Regular)
            };

            // Create controls
            _trainingControl = new TrainingControl(_dataManager);
            _testingControl = new TestingControl(_dataManager);
            _analyticsControl = new AnalyticsControl(_dataManager);
            _settingsControl = new SettingsControl(_dataManager);
            _loggerControl = new LoggerControl();

            // Add tabs
            _tabControl.TabPages.Add(CreateTabPage("Training", _trainingControl));
            _tabControl.TabPages.Add(CreateTabPage("Testing", _testingControl));
            _tabControl.TabPages.Add(CreateTabPage("Analytics", _analyticsControl));
            _tabControl.TabPages.Add(CreateTabPage("Settings", _settingsControl));
            _tabControl.TabPages.Add(CreateTabPage("Logger", _loggerControl));

            mainPanel.Controls.Add(_tabControl, 0, 0);

            // Create status strip
            _statusStrip = new StatusStrip
            {
                Dock = DockStyle.Bottom,
                GripStyle = ToolStripGripStyle.Hidden
            };

            _statusLabel = new ToolStripStatusLabel
            {
                Text = "Ready",
                Spring = true,
                TextAlign = ContentAlignment.MiddleLeft
            };

            _progressBar = new ToolStripProgressBar
            {
                Size = new Size(150, 16),
                Visible = false
            };

            _statusStrip.Items.Add(_statusLabel);
            _statusStrip.Items.Add(_progressBar);

            mainPanel.Controls.Add(_statusStrip, 0, 1);
        }

        /// <summary>
        /// Creates a tab page with the specified control.
        /// </summary>
        /// <param name="title">The tab title.</param>
        /// <param name="control">The control to add to the tab.</param>
        /// <returns>A new TabPage.</returns>
        private TabPage CreateTabPage(string title, Control control)
        {
            var tabPage = new TabPage(title)
            {
                Padding = new Padding(10),
                BackColor = SystemColors.Window
            };
            
            control.Dock = DockStyle.Fill;
            tabPage.Controls.Add(control);
            
            return tabPage;
        }

        /// <summary>
        /// Sets up event handlers.
        /// </summary>
        private void SetupEventHandlers()
        {
            // Form events
            this.Load += MainForm_Load;
            this.FormClosing += MainForm_FormClosing;
            this.KeyDown += MainForm_KeyDown;

            // Tab control events
            _tabControl.SelectedIndexChanged += TabControl_SelectedIndexChanged;

            // Control events
            _trainingControl.StatusChanged += Control_StatusChanged;
            _testingControl.StatusChanged += Control_StatusChanged;
            _analyticsControl.StatusChanged += Control_StatusChanged;
            _settingsControl.StatusChanged += Control_StatusChanged;
        }

        /// <summary>
        /// Sets up auto-save timer.
        /// </summary>
        private void SetupAutoSave()
        {
            var settings = _dataManager.GetSettings();
            
            _autoSaveTimer = new Timer
            {
                Interval = settings.AutoSaveInterval * 1000 // Convert to milliseconds
            };
            
            _autoSaveTimer.Tick += AutoSaveTimer_Tick;
            
            if (settings.AutoSave)
            {
                _autoSaveTimer.Start();
            }
        }

        /// <summary>
        /// Handles form load event.
        /// </summary>
        private void MainForm_Load(object? sender, EventArgs e)
        {
            try
            {
                UpdateStatus("Application loaded successfully");
                Logger.Log("Main form loaded");
                
                // Refresh analytics on load
                _analyticsControl.RefreshData();
                
                // Set initial tab
                _tabControl.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                Logger.LogException(ex, "Error loading main form");
                MessageBox.Show($"Error loading main form: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Handles form closing event.
        /// </summary>
        private void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
        {
            try
            {
                // Stop auto-save timer
                _autoSaveTimer.Stop();
                
                // Save all data
                UpdateStatus("Saving data...");
                ShowProgress(true);
                
                _dataManager.SaveAll();
                Logger.Flush();
                
                UpdateStatus("Data saved successfully");
                Logger.Log("Application shutdown completed");
            }
            catch (Exception ex)
            {
                Logger.LogException(ex, "Error during application shutdown");
                
                var result = MessageBox.Show(
                    $"Error saving data: {ex.Message}\n\nDo you want to continue shutting down?",
                    "Save Error",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);
                
                if (result == DialogResult.No)
                {
                    e.Cancel = true;
                }
            }
            finally
            {
                ShowProgress(false);
            }
        }

        /// <summary>
        /// Handles form key down event.
        /// </summary>
        private void MainForm_KeyDown(object? sender, KeyEventArgs e)
        {
            // Handle keyboard shortcuts
            if (e.Control)
            {
                switch (e.KeyCode)
                {
                    case Keys.S:
                        // Ctrl+S - Save data
                        SaveData();
                        e.Handled = true;
                        break;
                    case Keys.L:
                        // Ctrl+L - Clear logger
                        _loggerControl.ClearLog();
                        e.Handled = true;
                        break;
                    case Keys.R:
                        // Ctrl+R - Refresh analytics
                        _analyticsControl.RefreshData();
                        e.Handled = true;
                        break;
                }
            }
        }

        /// <summary>
        /// Handles tab control selected index changed event.
        /// </summary>
        private void TabControl_SelectedIndexChanged(object? sender, EventArgs e)
        {
            try
            {
                var selectedTab = _tabControl.SelectedTab?.Text;
                UpdateStatus($"Active tab: {selectedTab}");
                
                // Refresh data when switching to analytics tab
                if (selectedTab == "Analytics")
                {
                    _analyticsControl.RefreshData();
                }
            }
            catch (Exception ex)
            {
                Logger.LogException(ex, "Error switching tabs");
            }
        }

        /// <summary>
        /// Handles control status changed event.
        /// </summary>
        private void Control_StatusChanged(object? sender, StatusChangedEventArgs e)
        {
            UpdateStatus(e.Message);
            
            if (e.ShowProgress)
            {
                ShowProgress(true, e.Progress);
            }
            else
            {
                ShowProgress(false);
            }
        }

        /// <summary>
        /// Handles auto-save timer tick event.
        /// </summary>
        private void AutoSaveTimer_Tick(object? sender, EventArgs e)
        {
            try
            {
                UpdateStatus("Auto-saving data...");
                _dataManager.SaveAll();
                UpdateStatus("Auto-save completed");
            }
            catch (Exception ex)
            {
                Logger.LogException(ex, "Error during auto-save");
                UpdateStatus("Auto-save failed");
            }
        }

        /// <summary>
        /// Updates the status label.
        /// </summary>
        /// <param name="message">The status message.</param>
        private void UpdateStatus(string message)
        {
            if (_statusLabel.InvokeRequired)
            {
                _statusLabel.Invoke(new Action(() => _statusLabel.Text = message));
            }
            else
            {
                _statusLabel.Text = message;
            }
        }

        /// <summary>
        /// Shows or hides the progress bar.
        /// </summary>
        /// <param name="show">Whether to show the progress bar.</param>
        /// <param name="progress">The progress value (optional).</param>
        private void ShowProgress(bool show, int progress = 0)
        {
            if (_progressBar.InvokeRequired)
            {
                _progressBar.Invoke(new Action(() => 
                {
                    _progressBar.Visible = show;
                    if (show && progress > 0)
                    {
                        _progressBar.Value = progress;
                    }
                }));
            }
            else
            {
                _progressBar.Visible = show;
                if (show && progress > 0)
                {
                    _progressBar.Value = progress;
                }
            }
        }

        /// <summary>
        /// Saves data manually.
        /// </summary>
        private void SaveData()
        {
            try
            {
                UpdateStatus("Saving data...");
                ShowProgress(true);
                
                _dataManager.SaveAll();
                
                UpdateStatus("Data saved successfully");
                Logger.Log("Manual save completed");
            }
            catch (Exception ex)
            {
                Logger.LogException(ex, "Error during manual save");
                MessageBox.Show($"Error saving data: {ex.Message}", "Save Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                UpdateStatus("Save failed");
            }
            finally
            {
                ShowProgress(false);
            }
        }

        /// <summary>
        /// Shows about dialog.
        /// </summary>
        private void ShowAboutDialog()
        {
            var aboutText = $"{Constants.APP_NAME} v{Constants.APP_VERSION}\n\n" +
                           $"Unified Information Field Theory (UIFT) v{Constants.UIFT_VERSION}\n\n" +
                           $"Framework: .NET Framework 4.8.1\n" +
                           $"Language: C# 9\n" +
                           $"Platform: Windows Forms\n\n" +
                           $"© 2024 Project Prometheus\n" +
                           $"All rights reserved.";

            MessageBox.Show(aboutText, "About", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }

    /// <summary>
    /// Event arguments for status changed events.
    /// </summary>
    public class StatusChangedEventArgs : EventArgs
    {
        public string Message { get; }
        public bool ShowProgress { get; }
        public int Progress { get; }

        public StatusChangedEventArgs(string message, bool showProgress = false, int progress = 0)
        {
            Message = message;
            ShowProgress = showProgress;
            Progress = progress;
        }
    }
}