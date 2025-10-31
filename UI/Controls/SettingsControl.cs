using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using ProjectPrometheus.Core.Data.Managers;
using ProjectPrometheus.Core.Utils;

namespace ProjectPrometheus.UI.Controls
{
    /// <summary>
    /// Settings control for configuring application preferences.
    /// </summary>
    public partial class SettingsControl : UserControl
    {
        private readonly DataManager _dataManager;
        private Button _btnSave;
        private Button _btnReset;
        private Button _btnLoadDefaults;
        private Label _lblStatus;
        private TabControl _tabControl;
        private TabPage _tabGeneral;
        private TabPage _tabTraining;
        private TabPage _tabPerformance;
        private TabPage _tabAdvanced;

        // General settings
        private CheckBox _chkAutoSave;
        private NumericUpDown _numAutoSaveInterval;
        private ComboBox _cmbDefaultCulture;
        private CheckBox _chkEnableLogging;
        private ComboBox _cmbLogLevel;

        // Training settings
        private NumericUpDown _numTunnelingThreshold;
        private NumericUpDown _numGoldenTolerance;
        private NumericUpDown _numMaxCacheSize;
        private NumericUpDown _numMaxDocumentsInMemory;

        // Performance settings
        private CheckBox _chkEnableRelativisticCalculations;
        private CheckBox _chkEnableGoldenResonance;
        private NumericUpDown _numMaxResponseTime;
        private NumericUpDown _numMaxMemoryUsage;

        // Advanced settings
        private TextBox _txtDataPath;
        private Button _btnBrowseDataPath;
        private CheckBox _chkDebugMode;
        private NumericUpDown _numMaxRetryAttempts;

        public SettingsControl(DataManager dataManager)
        {
            _dataManager = dataManager ?? throw new ArgumentNullException(nameof(dataManager));
            InitializeComponent();
            SetupEventHandlers();
            LoadCurrentSettings();
        }

        /// <summary>
        /// Occurs when the status changes.
        /// </summary>
        public event EventHandler<StatusChangedEventArgs>? StatusChanged;

        /// <summary>
        /// Initializes the component.
        /// </summary>
        private void InitializeComponent()
        {
            this.SuspendLayout();

            // Set control properties
            this.Dock = DockStyle.Fill;
            this.Padding = new Padding(10);
            this.BackColor = SystemColors.Window;

            // Create main layout
            var mainLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 2,
                ColumnCount = 1,
                RowStyles = 
                {
                    new RowStyle(SizeType.Percent, 90),
                    new RowStyle(SizeType.AutoSize)
                }
            };
            this.Controls.Add(mainLayout);

            // Create tab control
            _tabControl = new TabControl
            {
                Dock = DockStyle.Fill,
                Appearance = TabAppearance.FlatButtons,
                ItemSize = new Size(100, 30),
                Font = new Font("Segoe UI", 9F, FontStyle.Regular)
            };

            // Create tabs
            _tabGeneral = new TabPage("General");
            SetupGeneralTab();
            _tabControl.TabPages.Add(_tabGeneral);

            _tabTraining = new TabPage("Training");
            SetupTrainingTab();
            _tabControl.TabPages.Add(_tabTraining);

            _tabPerformance = new TabPage("Performance");
            SetupPerformanceTab();
            _tabControl.TabPages.Add(_tabPerformance);

            _tabAdvanced = new TabPage("Advanced");
            SetupAdvancedTab();
            _tabControl.TabPages.Add(_tabAdvanced);

            mainLayout.Controls.Add(_tabControl, 0, 0);

            // Create button panel
            var buttonPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.RightToLeft,
                Height = 40,
                Padding = new Padding(0, 5, 0, 0)
            };

            _btnSave = new Button
            {
                Text = "Save",
                Width = 80,
                Height = 30,
                UseVisualStyleBackColor = true,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold)
            };

            _btnReset = new Button
            {
                Text = "Reset",
                Width = 80,
                Height = 30,
                UseVisualStyleBackColor = true
            };

            _btnLoadDefaults = new Button
            {
                Text = "Load Defaults",
                Width = 100,
                Height = 30,
                UseVisualStyleBackColor = true
            };

            _lblStatus = new Label
            {
                Text = "Settings ready",
                TextAlign = ContentAlignment.MiddleLeft,
                Height = 30,
                Font = new Font("Segoe UI", 8F),
                ForeColor = System.Drawing.Color.Gray,
                AutoSize = false,
                Width = 200
            };

            buttonPanel.Controls.Add(_btnSave);
            buttonPanel.Controls.Add(_btnReset);
            buttonPanel.Controls.Add(_btnLoadDefaults);
            buttonPanel.Controls.Add(_lblStatus);

            mainLayout.Controls.Add(buttonPanel, 0, 1);

            this.ResumeLayout(false);
        }

        /// <summary>
        /// Sets up the general tab.
        /// </summary>
        private void SetupGeneralTab()
        {
            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 6,
                ColumnCount = 2,
                Padding = new Padding(10),
                RowStyles = 
                {
                    new RowStyle(SizeType.AutoSize),
                    new RowStyle(SizeType.AutoSize),
                    new RowStyle(SizeType.AutoSize),
                    new RowStyle(SizeType.AutoSize),
                    new RowStyle(SizeType.AutoSize),
                    new RowStyle(SizeType.Percent, 100)
                },
                ColumnStyles = 
                {
                    new ColumnStyle(SizeType.AutoSize),
                    new ColumnStyle(SizeType.Percent, 100)
                }
            };

            // Auto-save
            layout.Controls.Add(new Label { Text = "Auto-save:", Height = 25 }, 0, 0);
            _chkAutoSave = new CheckBox { Height = 25 };
            layout.Controls.Add(_chkAutoSave, 1, 0);

            // Auto-save interval
            layout.Controls.Add(new Label { Text = "Auto-save interval (seconds):", Height = 25 }, 0, 1);
            _numAutoSaveInterval = new NumericUpDown { Height = 25, Minimum = 30, Maximum = 3600, Value = 300 };
            layout.Controls.Add(_numAutoSaveInterval, 1, 1);

            // Default culture
            layout.Controls.Add(new Label { Text = "Default culture:", Height = 25 }, 0, 2);
            _cmbDefaultCulture = new ComboBox { Height = 25, DropDownStyle = ComboBoxStyle.DropDownList };
            layout.Controls.Add(_cmbDefaultCulture, 1, 2);

            // Enable logging
            layout.Controls.Add(new Label { Text = "Enable logging:", Height = 25 }, 0, 3);
            _chkEnableLogging = new CheckBox { Height = 25 };
            layout.Controls.Add(_chkEnableLogging, 1, 3);

            // Log level
            layout.Controls.Add(new Label { Text = "Log level:", Height = 25 }, 0, 4);
            _cmbLogLevel = new ComboBox { Height = 25, DropDownStyle = ComboBoxStyle.DropDownList };
            layout.Controls.Add(_cmbLogLevel, 1, 4);

            PopulateGeneralControls();
            _tabGeneral.Controls.Add(layout);
        }

        /// <summary>
        /// Sets up the training tab.
        /// </summary>
        private void SetupTrainingTab()
        {
            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 5,
                ColumnCount = 2,
                Padding = new Padding(10),
                RowStyles = 
                {
                    new RowStyle(SizeType.AutoSize),
                    new RowStyle(SizeType.AutoSize),
                    new RowStyle(SizeType.AutoSize),
                    new RowStyle(SizeType.AutoSize),
                    new RowStyle(SizeType.Percent, 100)
                },
                ColumnStyles = 
                {
                    new ColumnStyle(SizeType.AutoSize),
                    new ColumnStyle(SizeType.Percent, 100)
                }
            };

            // Tunneling threshold
            layout.Controls.Add(new Label { Text = "Tunneling threshold:", Height = 25 }, 0, 0);
            _numTunnelingThreshold = new NumericUpDown { Height = 25, Minimum = 0, Maximum = 100, Value = 70, DecimalPlaces = 2 };
            layout.Controls.Add(_numTunnelingThreshold, 1, 0);

            // Golden tolerance
            layout.Controls.Add(new Label { Text = "Golden tolerance:", Height = 25 }, 0, 1);
            _numGoldenTolerance = new NumericUpDown { Height = 25, Minimum = 0, Maximum = 100, Value = 10, DecimalPlaces = 2 };
            layout.Controls.Add(_numGoldenTolerance, 1, 1);

            // Max cache size
            layout.Controls.Add(new Label { Text = "Max cache size:", Height = 25 }, 0, 2);
            _numMaxCacheSize = new NumericUpDown { Height = 25, Minimum = 100, Maximum = 10000, Value = 1000 };
            layout.Controls.Add(_numMaxCacheSize, 1, 2);

            // Max documents in memory
            layout.Controls.Add(new Label { Text = "Max documents in memory:", Height = 25 }, 0, 3);
            _numMaxDocumentsInMemory = new NumericUpDown { Height = 25, Minimum = 100, Maximum = 100000, Value = 10000 };
            layout.Controls.Add(_numMaxDocumentsInMemory, 1, 3);

            _tabTraining.Controls.Add(layout);
        }

        /// <summary>
        /// Sets up the performance tab.
        /// </summary>
        private void SetupPerformanceTab()
        {
            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 5,
                ColumnCount = 2,
                Padding = new Padding(10),
                RowStyles = 
                {
                    new RowStyle(SizeType.AutoSize),
                    new RowStyle(SizeType.AutoSize),
                    new RowStyle(SizeType.AutoSize),
                    new RowStyle(SizeType.AutoSize),
                    new RowStyle(SizeType.Percent, 100)
                },
                ColumnStyles = 
                {
                    new ColumnStyle(SizeType.AutoSize),
                    new ColumnStyle(SizeType.Percent, 100)
                }
            };

            // Enable relativistic calculations
            layout.Controls.Add(new Label { Text = "Enable relativistic calculations:", Height = 25 }, 0, 0);
            _chkEnableRelativisticCalculations = new CheckBox { Height = 25 };
            layout.Controls.Add(_chkEnableRelativisticCalculations, 1, 0);

            // Enable golden resonance
            layout.Controls.Add(new Label { Text = "Enable golden resonance:", Height = 25 }, 0, 1);
            _chkEnableGoldenResonance = new CheckBox { Height = 25 };
            layout.Controls.Add(_chkEnableGoldenResonance, 1, 1);

            // Max response time
            layout.Controls.Add(new Label { Text = "Max response time (ms):", Height = 25 }, 0, 2);
            _numMaxResponseTime = new NumericUpDown { Height = 25, Minimum = 1000, Maximum = 60000, Value = 5000 };
            layout.Controls.Add(_numMaxResponseTime, 1, 2);

            // Max memory usage
            layout.Controls.Add(new Label { Text = "Max memory usage (MB):", Height = 25 }, 0, 3);
            _numMaxMemoryUsage = new NumericUpDown { Height = 25, Minimum = 128, Maximum = 8192, Value = 1024 };
            layout.Controls.Add(_numMaxMemoryUsage, 1, 3);

            _tabPerformance.Controls.Add(layout);
        }

        /// <summary>
        /// Sets up the advanced tab.
        /// </summary>
        private void SetupAdvancedTab()
        {
            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 5,
                ColumnCount = 3,
                Padding = new Padding(10),
                RowStyles = 
                {
                    new RowStyle(SizeType.AutoSize),
                    new RowStyle(SizeType.AutoSize),
                    new RowStyle(SizeType.AutoSize),
                    new RowStyle(SizeType.AutoSize),
                    new RowStyle(SizeType.Percent, 100)
                },
                ColumnStyles = 
                {
                    new ColumnStyle(SizeType.AutoSize),
                    new ColumnStyle(SizeType.Percent, 100),
                    new ColumnStyle(SizeType.AutoSize)
                }
            };

            // Data path
            layout.Controls.Add(new Label { Text = "Data path:", Height = 25 }, 0, 0);
            _txtDataPath = new TextBox { Height = 25, ReadOnly = true };
            layout.Controls.Add(_txtDataPath, 1, 0);
            _btnBrowseDataPath = new Button { Text = "Browse...", Width = 80, Height = 25 };
            layout.Controls.Add(_btnBrowseDataPath, 2, 0);

            // Debug mode
            layout.Controls.Add(new Label { Text = "Debug mode:", Height = 25 }, 0, 1);
            _chkDebugMode = new CheckBox { Height = 25 };
            layout.Controls.Add(_chkDebugMode, 1, 1);
            layout.Controls.Add(new Label(), 2, 1);

            // Max retry attempts
            layout.Controls.Add(new Label { Text = "Max retry attempts:", Height = 25 }, 0, 2);
            _numMaxRetryAttempts = new NumericUpDown { Height = 25, Minimum = 1, Maximum = 10, Value = 3 };
            layout.Controls.Add(_numMaxRetryAttempts, 1, 2);
            layout.Controls.Add(new Label(), 2, 2);

            _tabAdvanced.Controls.Add(layout);
        }

        /// <summary>
        /// Populates general controls.
        /// </summary>
        private void PopulateGeneralControls()
        {
            // Populate cultures
            var cultures = new[]
            {
                new { Name = "English", Value = "en-US" },
                new { Name = "العربية", Value = "ar-SA" },
                new { Name = "Español", Value = "es-ES" },
                new { Name = "Français", Value = "fr-FR" },
                new { Name = "Deutsch", Value = "de-DE" },
                new { Name = "中文", Value = "zh-CN" },
                new { Name = "日本語", Value = "ja-JP" },
                new { Name = "Русский", Value = "ru-RU" },
                new { Name = "Italiano", Value = "it-IT" },
                new { Name = "Português", Value = "pt-BR" }
            };

            _cmbDefaultCulture.DataSource = cultures;
            _cmbDefaultCulture.DisplayMember = "Name";
            _cmbDefaultCulture.ValueMember = "Value";

            // Populate log levels
            var logLevels = new[]
            {
                new { Name = "Debug", Value = "Debug" },
                new { Name = "Info", Value = "Info" },
                new { Name = "Warning", Value = "Warning" },
                new { Name = "Error", Value = "Error" },
                new { Name = "Critical", Value = "Critical" }
            };

            _cmbLogLevel.DataSource = logLevels;
            _cmbLogLevel.DisplayMember = "Name";
            _cmbLogLevel.ValueMember = "Value";
        }

        /// <summary>
        /// Sets up event handlers.
        /// </summary>
        private void SetupEventHandlers()
        {
            _btnSave.Click += BtnSave_Click;
            _btnReset.Click += BtnReset_Click;
            _btnLoadDefaults.Click += BtnLoadDefaults_Click;
            _btnBrowseDataPath.Click += BtnBrowseDataPath_Click;
        }

        /// <summary>
        /// Loads current settings.
        /// </summary>
        private void LoadCurrentSettings()
        {
            try
            {
                var settings = _dataManager.GetSettings();

                // General settings
                _chkAutoSave.Checked = settings.AutoSave;
                _numAutoSaveInterval.Value = settings.AutoSaveInterval;
                _cmbDefaultCulture.SelectedValue = settings.DefaultCulture;
                _chkEnableLogging.Checked = settings.EnableLogging;
                _cmbLogLevel.SelectedValue = settings.LogLevel;

                // Training settings
                _numTunnelingThreshold.Value = (decimal)(settings.TunnelingThreshold * 100);
                _numGoldenTolerance.Value = (decimal)(settings.GoldenTolerance * 100);
                _numMaxCacheSize.Value = settings.MaxCacheSize;
                _numMaxDocumentsInMemory.Value = settings.MaxDocumentsInMemory;

                // Performance settings
                _chkEnableRelativisticCalculations.Checked = settings.EnableRelativisticCalculations;
                _chkEnableGoldenResonance.Checked = settings.EnableGoldenResonance;
                _numMaxResponseTime.Value = Constants.PerformanceThresholds.MAX_RESPONSE_TIME_MS;
                _numMaxMemoryUsage.Value = Constants.PerformanceThresholds.MAX_MEMORY_USAGE_MB;

                // Advanced settings
                _txtDataPath.Text = Program.DataPath;
                _chkDebugMode.Checked = false; // Not in settings model
                _numMaxRetryAttempts.Value = Constants.MAX_RETRY_ATTEMPTS;

                OnStatusChanged(new StatusChangedEventArgs("Settings loaded successfully"));
            }
            catch (Exception ex)
            {
                Logger.LogException(ex, "Error loading settings");
                OnStatusChanged(new StatusChangedEventArgs("Failed to load settings"));
            }
        }

        /// <summary>
        /// Handles save button click.
        /// </summary>
        private void BtnSave_Click(object? sender, EventArgs e)
        {
            try
            {
                var settings = new Core.Data.Models.SettingsModel
                {
                    Id = Guid.NewGuid(),
                    Version = Constants.APP_VERSION,
                    AutoSave = _chkAutoSave.Checked,
                    AutoSaveInterval = (int)_numAutoSaveInterval.Value,
                    DefaultCulture = _cmbDefaultCulture.SelectedValue?.ToString() ?? "en-US",
                    TunnelingThreshold = (double)_numTunnelingThreshold.Value / 100,
                    GoldenTolerance = (double)_numGoldenTolerance.Value / 100,
                    MaxCacheSize = (int)_numMaxCacheSize.Value,
                    MaxDocumentsInMemory = (int)_numMaxDocumentsInMemory.Value,
                    EnableRelativisticCalculations = _chkEnableRelativisticCalculations.Checked,
                    EnableGoldenResonance = _chkEnableGoldenResonance.Checked,
                    EnableLogging = _chkEnableLogging.Checked,
                    LogLevel = _cmbLogLevel.SelectedValue?.ToString() ?? "Info"
                };

                _dataManager.UpdateSettings(settings);
                OnStatusChanged(new StatusChangedEventArgs("Settings saved successfully"));
                MessageBox.Show("Settings saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                Logger.LogException(ex, "Error saving settings");
                MessageBox.Show($"Error saving settings: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                OnStatusChanged(new StatusChangedEventArgs("Failed to save settings"));
            }
        }

        /// <summary>
        /// Handles reset button click.
        /// </summary>
        private void BtnReset_Click(object? sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to reset all settings to their current values?", "Confirm Reset", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                LoadCurrentSettings();
                OnStatusChanged(new StatusChangedEventArgs("Settings reset to current values"));
            }
        }

        /// <summary>
        /// Handles load defaults button click.
        /// </summary>
        private void BtnLoadDefaults_Click(object? sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to load default settings?", "Confirm Load Defaults", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                LoadDefaultSettings();
                OnStatusChanged(new StatusChangedEventArgs("Default settings loaded"));
            }
        }

        /// <summary>
        /// Handles browse data path button click.
        /// </summary>
        private void BtnBrowseDataPath_Click(object? sender, EventArgs e)
        {
            using var folderBrowserDialog = new FolderBrowserDialog
            {
                Description = "Select data folder",
                SelectedPath = _txtDataPath.Text,
                ShowNewFolderButton = true
            };

            if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
            {
                _txtDataPath.Text = folderBrowserDialog.SelectedPath;
            }
        }

        /// <summary>
        /// Loads default settings.
        /// </summary>
        private void LoadDefaultSettings()
        {
            // General settings
            _chkAutoSave.Checked = true;
            _numAutoSaveInterval.Value = Constants.DEFAULT_AUTO_SAVE_INTERVAL;
            _cmbDefaultCulture.SelectedValue = "en-US";
            _chkEnableLogging.Checked = true;
            _cmbLogLevel.SelectedValue = "Info";

            // Training settings
            _numTunnelingThreshold.Value = (decimal)(Constants.DEFAULT_TUNNELING_THRESHOLD * 100);
            _numGoldenTolerance.Value = (decimal)(Constants.DEFAULT_GOLDEN_TOLERANCE * 100);
            _numMaxCacheSize.Value = Constants.DEFAULT_CACHE_SIZE;
            _numMaxDocumentsInMemory.Value = Constants.DEFAULT_MAX_DOCUMENTS_IN_MEMORY;

            // Performance settings
            _chkEnableRelativisticCalculations.Checked = true;
            _chkEnableGoldenResonance.Checked = true;
            _numMaxResponseTime.Value = Constants.PerformanceThresholds.MAX_RESPONSE_TIME_MS;
            _numMaxMemoryUsage.Value = Constants.PerformanceThresholds.MAX_MEMORY_USAGE_MB;

            // Advanced settings
            _txtDataPath.Text = Program.DataPath;
            _chkDebugMode.Checked = false;
            _numMaxRetryAttempts.Value = Constants.MAX_RETRY_ATTEMPTS;
        }

        /// <summary>
        /// Raises the StatusChanged event.
        /// </summary>
        protected virtual void OnStatusChanged(StatusChangedEventArgs e)
        {
            StatusChanged?.Invoke(this, e);
        }
    }
}