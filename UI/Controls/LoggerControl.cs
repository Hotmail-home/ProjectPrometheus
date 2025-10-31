using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;
using ProjectPrometheus.Core.Utils;

namespace ProjectPrometheus.UI.Controls
{
    /// <summary>
    /// Logger control for displaying application logs.
    /// </summary>
    public partial class LoggerControl : UserControl
    {
        private RichTextBox _rtbLog;
        private Button _btnClear;
        private Button _btnRefresh;
        private Button _btnSave;
        private ComboBox _cmbLogLevel;
        private CheckBox _chkAutoScroll;
        private Label _lblStatus;
        private ToolStrip _toolStrip;
        private Timer _refreshTimer;

        public LoggerControl()
        {
            InitializeComponent();
            SetupEventHandlers();
            SetupRefreshTimer();
            RefreshLog();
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
            this.Padding = new Padding(5);
            this.BackColor = SystemColors.Window;

            // Create main layout
            var mainLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 2,
                ColumnCount = 1,
                RowStyles = 
                {
                    new RowStyle(SizeType.AutoSize),
                    new RowStyle(SizeType.Percent, 100)
                }
            };
            this.Controls.Add(mainLayout);

            // Create tool strip
            _toolStrip = new ToolStrip
            {
                GripStyle = ToolStripGripStyle.Hidden,
                Height = 30
            };

            // Add tool strip items
            _btnClear = new ToolStripButton("Clear", null, BtnClear_Click)
            {
                DisplayStyle = ToolStripItemDisplayStyle.Text
            };

            _btnRefresh = new ToolStripButton("Refresh", null, BtnRefresh_Click)
            {
                DisplayStyle = ToolStripItemDisplayStyle.Text
            };

            _btnSave = new ToolStripButton("Save", null, BtnSave_Click)
            {
                DisplayStyle = ToolStripItemDisplayStyle.Text
            };

            var toolStripSeparator = new ToolStripSeparator();

            var lblLevelLabel = new ToolStripLabel("Level:");
            _cmbLogLevel = new ToolStripComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Width = 80
            };

            _chkAutoScroll = new ToolStripCheckBox("Auto Scroll")
            {
                Checked = true
            };

            _toolStrip.Items.AddRange(new ToolStripItem[]
            {
                _btnClear,
                _btnRefresh,
                _btnSave,
                toolStripSeparator,
                lblLevelLabel,
                _cmbLogLevel,
                _chkAutoScroll
            });

            mainLayout.Controls.Add(_toolStrip, 0, 0);

            // Create log display
            _rtbLog = new RichTextBox
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                BackColor = System.Drawing.Color.FromArgb(30, 30, 30),
                ForeColor = System.Drawing.Color.LightGreen,
                Font = new Font("Consolas", 9F),
                ScrollBars = RichTextBoxScrollBars.Vertical,
                WordWrap = false
            };

            mainLayout.Controls.Add(_rtbLog, 0, 1);

            // Populate log level combo box
            PopulateLogLevelCombo();

            this.ResumeLayout(false);
        }

        /// <summary>
        /// Populates the log level combo box.
        /// </summary>
        private void PopulateLogLevelCombo()
        {
            _cmbLogLevel.Items.AddRange(new[] { "All", "Debug", "Info", "Warning", "Error", "Critical" });
            _cmbLogLevel.SelectedIndex = 0;
        }

        /// <summary>
        /// Sets up event handlers.
        /// </summary>
        private void SetupEventHandlers()
        {
            _btnClear.Click += BtnClear_Click;
            _btnRefresh.Click += BtnRefresh_Click;
            _btnSave.Click += BtnSave_Click;
            _cmbLogLevel.SelectedIndexChanged += CmbLogLevel_SelectedIndexChanged;
            _chkAutoScroll.CheckedChanged += ChkAutoScroll_CheckedChanged;
        }

        /// <summary>
        /// Sets up the refresh timer.
        /// </summary>
        private void SetupRefreshTimer()
        {
            _refreshTimer = new Timer
            {
                Interval = 5000 // Refresh every 5 seconds
            };
            _refreshTimer.Tick += RefreshTimer_Tick;
            _refreshTimer.Start();
        }

        /// <summary>
        /// Handles clear button click.
        /// </summary>
        private void BtnClear_Click(object? sender, EventArgs e)
        {
            try
            {
                Logger.ClearBuffer();
                _rtbLog.Clear();
                OnStatusChanged(new StatusChangedEventArgs("Log cleared"));
            }
            catch (Exception ex)
            {
                Logger.LogException(ex, "Error clearing log");
                MessageBox.Show($"Error clearing log: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Handles refresh button click.
        /// </summary>
        private void BtnRefresh_Click(object? sender, EventArgs e)
        {
            RefreshLog();
        }

        /// <summary>
        /// Handles save button click.
        /// </summary>
        private void BtnSave_Click(object? sender, EventArgs e)
        {
            try
            {
                using var saveFileDialog = new SaveFileDialog
                {
                    Filter = "Text files (*.txt)|*.txt|Log files (*.log)|*.log|All files (*.*)|*.*",
                    Title = "Save Log",
                    FileName = $"prometheus_log_{DateTime.Now:yyyyMMdd_HHmmss}.txt"
                };

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    File.WriteAllText(saveFileDialog.FileName, _rtbLog.Text);
                    OnStatusChanged(new StatusChangedEventArgs($"Log saved to: {saveFileDialog.FileName}"));
                    MessageBox.Show("Log saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                Logger.LogException(ex, "Error saving log");
                MessageBox.Show($"Error saving log: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Handles log level selection changed.
        /// </summary>
        private void CmbLogLevel_SelectedIndexChanged(object? sender, EventArgs e)
        {
            RefreshLog();
        }

        /// <summary>
        /// Handles auto scroll check box changed.
        /// </summary>
        private void ChkAutoScroll_CheckedChanged(object? sender, EventArgs e)
        {
            if (_chkAutoScroll.Checked && _rtbLog.TextLength > 0)
            {
                _rtbLog.SelectionStart = _rtbLog.TextLength;
                _rtbLog.ScrollToCaret();
            }
        }

        /// <summary>
        /// Handles refresh timer tick.
        /// </summary>
        private void RefreshTimer_Tick(object? sender, EventArgs e)
        {
            try
            {
                var currentLog = Logger.GetLogBuffer();
                if (currentLog != _rtbLog.Text)
                {
                    this.Invoke(new Action(() => RefreshLog()));
                }
            }
            catch
            {
                // Ignore timer errors
            }
        }

        /// <summary>
        /// Refreshes the log display.
        /// </summary>
        public void RefreshLog()
        {
            try
            {
                string logContent = Logger.GetLogBuffer();
                string selectedLevel = _cmbLogLevel.SelectedItem?.ToString() ?? "All";

                if (selectedLevel != "All")
                {
                    logContent = FilterLogByLevel(logContent, selectedLevel);
                }

                // Preserve current scroll position
                int currentScrollPos = _rtbLog.GetFirstCharIndexOfCurrentLine();
                bool wasAtBottom = _rtbLog.SelectionStart == _rtbLog.TextLength;

                _rtbLog.Text = logContent;

                // Apply syntax highlighting
                ApplySyntaxHighlighting();

                // Restore scroll position
                if (_chkAutoScroll.Checked || wasAtBottom)
                {
                    _rtbLog.SelectionStart = _rtbLog.TextLength;
                    _rtbLog.ScrollToCaret();
                }
                else
                {
                    _rtbLog.SelectionStart = currentScrollPos;
                    _rtbLog.ScrollToCaret();
                }

                OnStatusChanged(new StatusChangedEventArgs($"Log refreshed ({logContent.Length} characters)"));
            }
            catch (Exception ex)
            {
                Logger.LogException(ex, "Error refreshing log");
            }
        }

        /// <summary>
        /// Filters log content by level.
        /// </summary>
        private string FilterLogByLevel(string logContent, string level)
        {
            if (string.IsNullOrWhiteSpace(logContent) || level == "All")
                return logContent;

            var lines = logContent.Split(new[] { Environment.NewLine }, StringSplitOptions.RemoveEmptyEntries);
            var filteredLines = lines.Where(line => line.Contains($"[{level}]")).ToList();
            
            return string.Join(Environment.NewLine, filteredLines);
        }

        /// <summary>
        /// Applies syntax highlighting to the log content.
        /// </summary>
        private void ApplySyntaxHighlighting()
        {
            try
            {
                _rtbLog.SelectAll();
                _rtbLog.SelectionColor = System.Drawing.Color.LightGreen;

                // Highlight different log levels
                HighlightText("[ERROR]", System.Drawing.Color.Red);
                HighlightText("[CRITICAL]", System.Drawing.Color.Red);
                HighlightText("[WARNING]", System.Drawing.Color.Yellow);
                HighlightText("[DEBUG]", System.Drawing.Color.Cyan);
                HighlightText("[INFO]", System.Drawing.Color.White);

                // Highlight timestamps
                HighlightTimestamps();
            }
            catch (Exception ex)
            {
                Logger.LogException(ex, "Error applying syntax highlighting");
            }
        }

        /// <summary>
        /// Highlights text with the specified color.
        /// </summary>
        private void HighlightText(string text, System.Drawing.Color color)
        {
            int index = 0;
            while ((index = _rtbLog.Find(text, index, RichTextBoxFinds.None)) >= 0)
            {
                _rtbLog.SelectionStart = index;
                _rtbLog.SelectionLength = text.Length;
                _rtbLog.SelectionColor = color;
                index += text.Length;
            }
        }

        /// <summary>
        /// Highlights timestamps in the log.
        /// </summary>
        private void HighlightTimestamps()
        {
            // Simple timestamp pattern matching
            var regex = new System.Text.RegularExpressions.Regex(@"\[\d{4}-\d{2}-\d{2} \d{2}:\d{2}:\d{2}\.\d{3}\]");
            var matches = regex.Matches(_rtbLog.Text);

            foreach (System.Text.RegularExpressions.Match match in matches)
            {
                _rtbLog.SelectionStart = match.Index;
                _rtbLog.SelectionLength = match.Length;
                _rtbLog.SelectionColor = System.Drawing.Color.Gray;
            }
        }

        /// <summary>
        /// Clears the log display.
        /// </summary>
        public void ClearLog()
        {
            _rtbLog.Clear();
            OnStatusChanged(new StatusChangedEventArgs("Log display cleared"));
        }

        /// <summary>
        /// Raises the StatusChanged event.
        /// </summary>
        protected virtual void OnStatusChanged(StatusChangedEventArgs e)
        {
            StatusChanged?.Invoke(this, e);
        }

        /// <summary>
        /// Clean up resources.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _refreshTimer?.Stop();
                _refreshTimer?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}