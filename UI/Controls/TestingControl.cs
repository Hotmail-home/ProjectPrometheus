using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using ProjectPrometheus.Core.Data.Managers;
using ProjectPrometheus.Core.Utils;

namespace ProjectPrometheus.UI.Controls
{
    /// <summary>
    /// Testing control for querying the trained system.
    /// </summary>
    public partial class TestingControl : UserControl
    {
        private readonly DataManager _dataManager;
        private TextBox _txtQuestion;
        private Button _btnAsk;
        private RichTextBox _rtbAnswer;
        private ComboBox _cmbCulture;
        private Label _lblStatus;
        private GroupBox _grpQuery;
        private GroupBox _grpResponse;
        private Core.Engines.UiftResponder? _responder;

        public TestingControl(DataManager dataManager)
        {
            _dataManager = dataManager ?? throw new ArgumentNullException(nameof(dataManager));
            InitializeComponent();
            SetupEventHandlers();
            PopulateCultures();
            InitializeResponder();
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
                    new RowStyle(SizeType.Percent, 40),
                    new RowStyle(SizeType.Percent, 60)
                }
            };
            this.Controls.Add(mainLayout);

            // Create query group
            _grpQuery = new GroupBox
            {
                Text = "Query",
                Dock = DockStyle.Fill,
                Padding = new Padding(10),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold)
            };

            var queryLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 4,
                ColumnCount = 2,
                RowStyles = 
                {
                    new RowStyle(SizeType.AutoSize),
                    new RowStyle(SizeType.Percent, 60),
                    new RowStyle(SizeType.AutoSize),
                    new RowStyle(SizeType.AutoSize)
                },
                ColumnStyles = 
                {
                    new ColumnStyle(SizeType.AutoSize),
                    new ColumnStyle(SizeType.Percent, 100)
                }
            };
            _grpQuery.Controls.Add(queryLayout);

            // Culture selection
            var cultureLabel = new Label
            {
                Text = "Culture:",
                TextAlign = ContentAlignment.MiddleLeft,
                Height = 25,
                Width = 60
            };
            queryLayout.Controls.Add(cultureLabel, 0, 0);

            _cmbCulture = new ComboBox
            {
                Dock = DockStyle.Fill,
                Height = 25,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            queryLayout.Controls.Add(_cmbCulture, 1, 0);

            // Question text box
            var questionLabel = new Label
            {
                Text = "Question:",
                TextAlign = ContentAlignment.MiddleLeft,
                Height = 25,
                Width = 60
            };
            queryLayout.Controls.Add(questionLabel, 0, 1);

            _txtQuestion = new TextBox
            {
                Dock = DockStyle.Fill,
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                Font = new Font("Segoe UI", 10F)
            };
            queryLayout.Controls.Add(_txtQuestion, 1, 1);

            // Ask button
            _btnAsk = new Button
            {
                Text = "Ask",
                Height = 35,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                UseVisualStyleBackColor = true,
                BackColor = System.Drawing.Color.FromArgb(0, 120, 215),
                ForeColor = System.Drawing.Color.White,
                FlatStyle = FlatStyle.Flat
            };
            _btnAsk.FlatAppearance.BorderSize = 0;
            queryLayout.Controls.Add(_btnAsk, 0, 2);
            queryLayout.SetColumnSpan(_btnAsk, 2);

            // Status label
            _lblStatus = new Label
            {
                Text = "Ready to answer questions",
                TextAlign = ContentAlignment.MiddleLeft,
                Height = 20,
                Font = new Font("Segoe UI", 8F),
                ForeColor = System.Drawing.Color.Gray
            };
            queryLayout.Controls.Add(_lblStatus, 0, 3);
            queryLayout.SetColumnSpan(_lblStatus, 2);

            mainLayout.Controls.Add(_grpQuery, 0, 0);

            // Create response group
            _grpResponse = new GroupBox
            {
                Text = "Response",
                Dock = DockStyle.Fill,
                Padding = new Padding(10),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold)
            };

            _rtbAnswer = new RichTextBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Consolas", 10F),
                ReadOnly = true,
                BackColor = System.Drawing.Color.FromArgb(248, 249, 250),
                ScrollBars = RichTextBoxScrollBars.Vertical
            };
            _grpResponse.Controls.Add(_rtbAnswer);

            mainLayout.Controls.Add(_grpResponse, 0, 1);

            this.ResumeLayout(false);
        }

        /// <summary>
        /// Sets up event handlers.
        /// </summary>
        private void SetupEventHandlers()
        {
            _btnAsk.Click += BtnAsk_Click;
            _txtQuestion.KeyDown += TxtQuestion_KeyDown;
        }

        /// <summary>
        /// Initializes the UIFT responder.
        /// </summary>
        private void InitializeResponder()
        {
            try
            {
                _responder = new Core.Engines.UiftResponder(_dataManager);
            }
            catch (Exception ex)
            {
                Logger.LogException(ex, "Error initializing responder");
                MessageBox.Show($"Error initializing responder: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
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
        /// Handles ask button click.
        /// </summary>
        private void BtnAsk_Click(object? sender, EventArgs e)
        {
            ProcessQuery();
        }

        /// <summary>
        /// Handles question text box key down.
        /// </summary>
        private void TxtQuestion_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && e.Control)
            {
                e.Handled = true;
                ProcessQuery();
            }
        }

        /// <summary>
        /// Processes the user query.
        /// </summary>
        private void ProcessQuery()
        {
            try
            {
                string question = _txtQuestion.Text.Trim();
                if (string.IsNullOrWhiteSpace(question))
                {
                    MessageBox.Show("Please enter a question.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                if (_responder == null)
                {
                    MessageBox.Show("Responder not initialized.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string cultureValue = _cmbCulture.SelectedValue?.ToString() ?? "en-US";
                var culture = new CultureInfo(cultureValue);

                OnStatusChanged(new StatusChangedEventArgs("Processing query...", true));
                _rtbAnswer.Clear();

                // Process query asynchronously
                Task.Run(() =>
                {
                    try
                    {
                        string response = _responder.Ask(question, culture);
                        
                        this.Invoke(new Action(() =>
                        {
                            _rtbAnswer.Text = response;
                            _rtbAnswer.SelectionStart = 0;
                            _rtbAnswer.ScrollToCaret();
                            OnStatusChanged(new StatusChangedEventArgs("Query processed successfully"));
                        }));
                    }
                    catch (Exception ex)
                    {
                        Logger.LogException(ex, "Error processing query");
                        this.Invoke(new Action(() =>
                        {
                            _rtbAnswer.Text = $"Error processing query: {ex.Message}";
                            OnStatusChanged(new StatusChangedEventArgs("Query processing failed"));
                        }));
                    }
                });
            }
            catch (Exception ex)
            {
                Logger.LogException(ex, "Error initiating query processing");
                MessageBox.Show($"Error processing query: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Clears the current query and response.
        /// </summary>
        public void ClearQuery()
        {
            _txtQuestion.Clear();
            _rtbAnswer.Clear();
            _lblStatus.Text = "Ready to answer questions";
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