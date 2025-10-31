using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using ProjectPrometheus.Core.Data.Managers;
using ProjectPrometheus.Core.Utils;

namespace ProjectPrometheus.UI.Controls
{
    /// <summary>
    /// Training control for adding and processing documents.
    /// </summary>
    public partial class TrainingControl : UserControl
    {
        private readonly DataManager _dataManager;
        private TextBox _txtInput;
        private Button _btnPaste;
        private Button _btnLoadFile;
        private Button _btnLoadUrl;
        private TextBox _txtUrl;
        private ComboBox _cmbCulture;
        private Button _btnTrain;
        private ProgressBar _progressBar;
        private Label _lblStatus;
        private GroupBox _grpInput;
        private GroupBox _grpOptions;
        private GroupBox _grpProgress;

        public TrainingControl(DataManager dataManager)
        {
            _dataManager = dataManager ?? throw new ArgumentNullException(nameof(dataManager));
            InitializeComponent();
            SetupEventHandlers();
            PopulateCultures();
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
                RowCount = 3,
                ColumnCount = 1,
                RowStyles = 
                {
                    new RowStyle(SizeType.Percent, 60),
                    new RowStyle(SizeType.Percent, 30),
                    new RowStyle(SizeType.Percent, 10)
                }
            };
            this.Controls.Add(mainLayout);

            // Create input group
            _grpInput = new GroupBox
            {
                Text = "Input Source",
                Dock = DockStyle.Fill,
                Padding = new Padding(10),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold)
            };

            var inputLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 4,
                ColumnCount = 2,
                RowStyles = 
                {
                    new RowStyle(SizeType.Percent, 70),
                    new RowStyle(SizeType.AutoSize),
                    new RowStyle(SizeType.AutoSize),
                    new RowStyle(SizeType.AutoSize)
                },
                ColumnStyles = 
                {
                    new ColumnStyle(SizeType.Percent, 70),
                    new ColumnStyle(SizeType.Percent, 30)
                }
            };
            _grpInput.Controls.Add(inputLayout);

            // Input text box
            _txtInput = new TextBox
            {
                Dock = DockStyle.Fill,
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                Font = new Font("Consolas", 10F)
            };
            inputLayout.Controls.Add(_txtInput, 0, 0);
            inputLayout.SetColumnSpan(_txtInput, 2);

            // Input buttons
            var buttonPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                Height = 30
            };

            _btnPaste = new Button
            {
                Text = "Paste",
                Width = 80,
                Height = 25,
                UseVisualStyleBackColor = true
            };

            _btnLoadFile = new Button
            {
                Text = "Load File",
                Width = 80,
                Height = 25,
                UseVisualStyleBackColor = true
            };

            _btnLoadUrl = new Button
            {
                Text = "Load URL",
                Width = 80,
                Height = 25,
                UseVisualStyleBackColor = true
            };

            buttonPanel.Controls.Add(_btnPaste);
            buttonPanel.Controls.Add(_btnLoadFile);
            buttonPanel.Controls.Add(_btnLoadUrl);

            inputLayout.Controls.Add(buttonPanel, 0, 1);
            inputLayout.SetColumnSpan(buttonPanel, 2);

            // URL input
            var urlLabel = new Label
            {
                Text = "URL:",
                TextAlign = ContentAlignment.MiddleLeft,
                Height = 25
            };
            inputLayout.Controls.Add(urlLabel, 0, 2);

            _txtUrl = new TextBox
            {
                Dock = DockStyle.Fill,
                Height = 25
            };
            inputLayout.Controls.Add(_txtUrl, 1, 2);

            // Culture selection
            var cultureLabel = new Label
            {
                Text = "Culture:",
                TextAlign = ContentAlignment.MiddleLeft,
                Height = 25
            };
            inputLayout.Controls.Add(cultureLabel, 0, 3);

            _cmbCulture = new ComboBox
            {
                Dock = DockStyle.Fill,
                Height = 25,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            inputLayout.Controls.Add(_cmbCulture, 1, 3);

            mainLayout.Controls.Add(_grpInput, 0, 0);

            // Create options group
            _grpOptions = new GroupBox
            {
                Text = "Training Options",
                Dock = DockStyle.Fill,
                Padding = new Padding(10),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold)
            };

            var optionsLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 2,
                ColumnCount = 2,
                RowStyles = 
                {
                    new RowStyle(SizeType.AutoSize),
                    new RowStyle(SizeType.AutoSize)
                },
                ColumnStyles = 
                {
                    new ColumnStyle(SizeType.Percent, 50),
                    new ColumnStyle(SizeType.Percent, 50)
                }
            };
            _grpOptions.Controls.Add(optionsLayout);

            // Train button
            _btnTrain = new Button
            {
                Text = "Train",
                Height = 40,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                UseVisualStyleBackColor = true,
                BackColor = System.Drawing.Color.FromArgb(0, 120, 215),
                ForeColor = System.Drawing.Color.White,
                FlatStyle = FlatStyle.Flat
            };
            _btnTrain.FlatAppearance.BorderSize = 0;
            optionsLayout.Controls.Add(_btnTrain, 0, 0);
            optionsLayout.SetColumnSpan(_btnTrain, 2);

            // Status label
            _lblStatus = new Label
            {
                Text = "Ready to train",
                TextAlign = ContentAlignment.MiddleLeft,
                Height = 25,
                Font = new Font("Segoe UI", 9F)
            };
            optionsLayout.Controls.Add(_lblStatus, 0, 1);
            optionsLayout.SetColumnSpan(_lblStatus, 2);

            mainLayout.Controls.Add(_grpOptions, 0, 1);

            // Create progress group
            _grpProgress = new GroupBox
            {
                Text = "Progress",
                Dock = DockStyle.Fill,
                Padding = new Padding(10),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold)
            };

            _progressBar = new ProgressBar
            {
                Dock = DockStyle.Fill,
                Height = 25,
                Style = ProgressBarStyle.Continuous
            };
            _grpProgress.Controls.Add(_progressBar);

            mainLayout.Controls.Add(_grpProgress, 0, 2);

            this.ResumeLayout(false);
        }

        /// <summary>
        /// Sets up event handlers.
        /// </summary>
        private void SetupEventHandlers()
        {
            _btnPaste.Click += BtnPaste_Click;
            _btnLoadFile.Click += BtnLoadFile_Click;
            _btnLoadUrl.Click += BtnLoadUrl_Click;
            _btnTrain.Click += BtnTrain_Click;
            _txtUrl.TextChanged += TxtUrl_TextChanged;
        }

        /// <summary>
        /// Populates the culture combo box.
        /// </summary>
        private void PopulateCultures()
        {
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

            _cmbCulture.DataSource = cultures;
            _cmbCulture.DisplayMember = "Name";
            _cmbCulture.ValueMember = "Value";
            _cmbCulture.SelectedIndex = 0;
        }

        /// <summary>
        /// Handles paste button click.
        /// </summary>
        private void BtnPaste_Click(object? sender, EventArgs e)
        {
            try
            {
                if (Clipboard.ContainsText())
                {
                    _txtInput.Text = Clipboard.GetText();
                    OnStatusChanged(new StatusChangedEventArgs("Text pasted successfully"));
                }
                else
                {
                    MessageBox.Show("No text available in clipboard.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                Logger.LogException(ex, "Error pasting text");
                MessageBox.Show($"Error pasting text: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Handles load file button click.
        /// </summary>
        private void BtnLoadFile_Click(object? sender, EventArgs e)
        {
            try
            {
                using var openFileDialog = new OpenFileDialog
                {
                    Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*",
                    Title = "Select a text file",
                    Multiselect = false
                };

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string content = File.ReadAllText(openFileDialog.FileName);
                    _txtInput.Text = content;
                    OnStatusChanged(new StatusChangedEventArgs($"File loaded: {Path.GetFileName(openFileDialog.FileName)}"));
                }
            }
            catch (Exception ex)
            {
                Logger.LogException(ex, "Error loading file");
                MessageBox.Show($"Error loading file: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Handles load URL button click.
        /// </summary>
        private void BtnLoadUrl_Click(object? sender, EventArgs e)
        {
            try
            {
                string url = _txtUrl.Text.Trim();
                if (string.IsNullOrWhiteSpace(url))
                {
                    MessageBox.Show("Please enter a valid URL.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                OnStatusChanged(new StatusChangedEventArgs("Loading content from URL...", true));

                // Load content asynchronously
                Task.Run(async () =>
                {
                    try
                    {
                        var webScraper = new WebScraper();
                        string content = await webScraper.ScrapeTextAsync(url);
                        
                        this.Invoke(new Action(() =>
                        {
                            _txtInput.Text = content;
                            OnStatusChanged(new StatusChangedEventArgs($"Content loaded from URL: {url}"));
                        }));
                    }
                    catch (Exception ex)
                    {
                        Logger.LogException(ex, $"Error loading URL: {url}");
                        this.Invoke(new Action(() =>
                        {
                            MessageBox.Show($"Error loading URL: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            OnStatusChanged(new StatusChangedEventArgs("Failed to load URL content"));
                        }));
                    }
                });
            }
            catch (Exception ex)
            {
                Logger.LogException(ex, "Error initiating URL load");
                MessageBox.Show($"Error loading URL: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Handles train button click.
        /// </summary>
        private void BtnTrain_Click(object? sender, EventArgs e)
        {
            try
            {
                string inputText = _txtInput.Text.Trim();
                if (string.IsNullOrWhiteSpace(inputText))
                {
                    MessageBox.Show("Please enter or load some text to train.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                string cultureValue = _cmbCulture.SelectedValue?.ToString() ?? "en-US";
                var culture = new CultureInfo(cultureValue);

                OnStatusChanged(new StatusChangedEventArgs("Training started...", true));
                _progressBar.Value = 0;

                // Train asynchronously
                Task.Run(() =>
                {
                    try
                    {
                        var trainer = new Core.Engines.UiftTrainer(_dataManager);
                        trainer.AddDocument(inputText, culture);
                        trainer.Save();

                        this.Invoke(new Action(() =>
                        {
                            _progressBar.Value = 100;
                            OnStatusChanged(new StatusChangedEventArgs("Training completed successfully"));
                            MessageBox.Show("Document trained successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }));
                    }
                    catch (Exception ex)
                    {
                        Logger.LogException(ex, "Error during training");
                        this.Invoke(new Action(() =>
                        {
                            MessageBox.Show($"Error during training: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            OnStatusChanged(new StatusChangedEventArgs("Training failed"));
                        }));
                    }
                });
            }
            catch (Exception ex)
            {
                Logger.LogException(ex, "Error initiating training");
                MessageBox.Show($"Error initiating training: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Handles URL text changed.
        /// </summary>
        private void TxtUrl_TextChanged(object? sender, EventArgs e)
        {
            _btnLoadUrl.Enabled = !string.IsNullOrWhiteSpace(_txtUrl.Text.Trim());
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