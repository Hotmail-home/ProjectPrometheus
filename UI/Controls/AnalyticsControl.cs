using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using ProjectPrometheus.Core.Data.Managers;
using ProjectPrometheus.Core.Utils;

namespace ProjectPrometheus.UI.Controls
{
    /// <summary>
    /// Analytics control for displaying system statistics and data analysis.
    /// </summary>
    public partial class AnalyticsControl : UserControl
    {
        private readonly DataManager _dataManager;
        private DataGridView _dgvDocuments;
        private ListView _lvStatistics;
        private Chart _chartDistribution;
        private Button _btnRefresh;
        private Label _lblStatus;
        private TabControl _tabControl;
        private TabPage _tabDocuments;
        private TabPage _tabStatistics;
        private TabPage _tabCharts;

        public AnalyticsControl(DataManager dataManager)
        {
            _dataManager = dataManager ?? throw new ArgumentNullException(nameof(dataManager));
            InitializeComponent();
            SetupEventHandlers();
            RefreshData();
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
                    new RowStyle(SizeType.Percent, 95),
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

            // Create documents tab
            _tabDocuments = new TabPage("Documents");
            SetupDocumentsTab();
            _tabControl.TabPages.Add(_tabDocuments);

            // Create statistics tab
            _tabStatistics = new TabPage("Statistics");
            SetupStatisticsTab();
            _tabControl.TabPages.Add(_tabStatistics);

            // Create charts tab
            _tabCharts = new TabPage("Charts");
            SetupChartsTab();
            _tabControl.TabPages.Add(_tabCharts);

            mainLayout.Controls.Add(_tabControl, 0, 0);

            // Create status panel
            var statusPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                Height = 30,
                Padding = new Padding(0, 5, 0, 0)
            };

            _btnRefresh = new Button
            {
                Text = "Refresh",
                Width = 80,
                Height = 25,
                UseVisualStyleBackColor = true
            };

            _lblStatus = new Label
            {
                Text = "Analytics ready",
                TextAlign = ContentAlignment.MiddleLeft,
                Height = 25,
                Font = new Font("Segoe UI", 8F),
                ForeColor = System.Drawing.Color.Gray,
                AutoSize = false,
                Width = 200
            };

            statusPanel.Controls.Add(_btnRefresh);
            statusPanel.Controls.Add(_lblStatus);

            mainLayout.Controls.Add(statusPanel, 0, 1);

            this.ResumeLayout(false);
        }

        /// <summary>
        /// Sets up the documents tab.
        /// </summary>
        private void SetupDocumentsTab()
        {
            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 1,
                ColumnCount = 1,
                Padding = new Padding(10)
            };

            _dgvDocuments = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToOrderColumns = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false,
                BackgroundColor = SystemColors.Window,
                BorderStyle = BorderStyle.Fixed3D
            };

            // Add columns
            _dgvDocuments.Columns.Add("Id", "ID");
            _dgvDocuments.Columns.Add("Culture", "Culture");
            _dgvDocuments.Columns.Add("ParticleCount", "Particles");
            _dgvDocuments.Columns.Add("StabilityScore", "Stability");
            _dgvDocuments.Columns.Add("GoldenRatioScore", "Golden Ratio");
            _dgvDocuments.Columns.Add("TrainingDate", "Training Date");

            // Configure columns
            _dgvDocuments.Columns["Id"].Visible = false;
            _dgvDocuments.Columns["StabilityScore"].DefaultCellStyle.Format = "F3";
            _dgvDocuments.Columns["GoldenRatioScore"].DefaultCellStyle.Format = "F3";
            _dgvDocuments.Columns["TrainingDate"].DefaultCellStyle.Format = "yyyy-MM-dd HH:mm";

            layout.Controls.Add(_dgvDocuments);
            _tabDocuments.Controls.Add(layout);
        }

        /// <summary>
        /// Sets up the statistics tab.
        /// </summary>
        private void SetupStatisticsTab()
        {
            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 1,
                ColumnCount = 1,
                Padding = new Padding(10)
            };

            _lvStatistics = new ListView
            {
                Dock = DockStyle.Fill,
                View = View.Details,
                FullRowSelect = true,
                GridLines = true,
                LabelEdit = false,
                BackColor = SystemColors.Window,
                BorderStyle = BorderStyle.Fixed3D
            };

            // Add columns
            _lvStatistics.Columns.Add("Metric", 150);
            _lvStatistics.Columns.Add("Value", 200);
            _lvStatistics.Columns.Add("Description", 400);

            layout.Controls.Add(_lvStatistics);
            _tabStatistics.Controls.Add(layout);
        }

        /// <summary>
        /// Sets up the charts tab.
        /// </summary>
        private void SetupChartsTab()
        {
            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 1,
                ColumnCount = 1,
                Padding = new Padding(10)
            };

            // Create a simple chart using Panel (since we don't have Chart control)
            _chartDistribution = new Chart
            {
                Dock = DockStyle.Fill,
                BackColor = SystemColors.Window,
                BorderStyle = BorderStyle.FixedSingle
            };

            layout.Controls.Add(_chartDistribution);
            _tabCharts.Controls.Add(layout);
        }

        /// <summary>
        /// Sets up event handlers.
        /// </summary>
        private void SetupEventHandlers()
        {
            _btnRefresh.Click += BtnRefresh_Click;
            _dgvDocuments.SelectionChanged += DgvDocuments_SelectionChanged;
            _tabControl.SelectedIndexChanged += TabControl_SelectedIndexChanged;
        }

        /// <summary>
        /// Handles refresh button click.
        /// </summary>
        private void BtnRefresh_Click(object? sender, EventArgs e)
        {
            RefreshData();
        }

        /// <summary>
        /// Handles documents grid selection changed.
        /// </summary>
        private void DgvDocuments_SelectionChanged(object? sender, EventArgs e)
        {
            if (_dgvDocuments.SelectedRows.Count > 0)
            {
                var selectedRow = _dgvDocuments.SelectedRows[0];
                string documentId = selectedRow.Cells["Id"].Value?.ToString() ?? "";
                OnStatusChanged(new StatusChangedEventArgs($"Selected document: {documentId}"));
            }
        }

        /// <summary>
        /// Handles tab control selected index changed.
        /// </summary>
        private void TabControl_SelectedIndexChanged(object? sender, EventArgs e)
        {
            var selectedTab = _tabControl.SelectedTab?.Text;
            OnStatusChanged(new StatusChangedEventArgs($"Active analytics tab: {selectedTab}"));
        }

        /// <summary>
        /// Refreshes all data in the analytics control.
        /// </summary>
        public void RefreshData()
        {
            try
            {
                OnStatusChanged(new StatusChangedEventArgs("Refreshing analytics data...", true));

                // Refresh documents grid
                RefreshDocumentsGrid();

                // Refresh statistics
                RefreshStatistics();

                // Refresh charts
                RefreshCharts();

                OnStatusChanged(new StatusChangedEventArgs("Analytics data refreshed successfully"));
            }
            catch (Exception ex)
            {
                Logger.LogException(ex, "Error refreshing analytics data");
                OnStatusChanged(new StatusChangedEventArgs("Failed to refresh analytics data"));
            }
        }

        /// <summary>
        /// Refreshes the documents grid.
        /// </summary>
        private void RefreshDocumentsGrid()
        {
            var documents = _dataManager.GetAllDocuments();
            
            _dgvDocuments.Rows.Clear();
            
            foreach (var doc in documents.OrderByDescending(d => d.TrainingDate))
            {
                var row = new object[]
                {
                    doc.Id.ToString(),
                    doc.Culture.Name,
                    doc.ParticleCount,
                    doc.StabilityScore,
                    doc.GoldenRatioScore,
                    doc.TrainingDate.ToString("yyyy-MM-dd HH:mm")
                };
                
                _dgvDocuments.Rows.Add(row);
            }

            _dgvDocuments.AutoResizeColumns();
        }

        /// <summary>
        /// Refreshes the statistics list.
        /// </summary>
        private void RefreshStatistics()
        {
            _lvStatistics.Items.Clear();

            // Basic statistics
            AddStatisticItem("Total Documents", _dataManager.GetDocumentCount().ToString(), "Total number of trained documents in the system");
            AddStatisticItem("Total Particles", _dataManager.GetTotalParticleCount().ToString(), "Total number of information particles across all documents");
            AddStatisticItem("Average Stability", _dataManager.GetAverageStability().ToString("F3"), "Average stability score across all documents");
            AddStatisticItem("Average Golden Ratio", _dataManager.GetAverageGoldenRatio().ToString("F3"), "Average golden ratio compliance score");
            AddStatisticItem("Last Training", _dataManager.GetLastTrainingDate().ToString("yyyy-MM-dd HH:mm"), "Date and time of the last training operation");

            // Culture distribution
            var cultureDistribution = _dataManager.GetCultureDistribution();
            AddStatisticItem("Cultures", cultureDistribution.Count.ToString(), "Number of different cultures/languages in the training data");

            // System information
            AddStatisticItem("System Version", Constants.APP_VERSION, "Current version of Project Prometheus");
            AddStatisticItem("UIFT Version", Constants.UIFT_VERSION, "Unified Information Field Theory version");
            AddStatisticItem("Data Path", Program.DataPath, "Path where data files are stored");
        }

        /// <summary>
        /// Adds a statistic item to the list view.
        /// </summary>
        private void AddStatisticItem(string metric, string value, string description)
        {
            var item = new ListViewItem(new[] { metric, value, description });
            _lvStatistics.Items.Add(item);
        }

        /// <summary>
        /// Refreshes the charts.
        /// </summary>
        private void RefreshCharts()
        {
            // Create a simple text-based chart since we don't have Chart control
            var cultureDistribution = _dataManager.GetCultureDistribution();
            
            var chartText = new StringBuilder();
            chartText.AppendLine("Culture Distribution:");
            chartText.AppendLine("==================");
            
            foreach (var kvp in cultureDistribution.OrderByDescending(x => x.Value))
            {
                int barLength = Math.Min(50, kvp.Value * 2); // Scale to max 50 characters
                string bar = new string('█', barLength);
                chartText.AppendLine($"{kvp.Key,-15} {bar} ({kvp.Value})");
            }
            
            _chartDistribution.Text = chartText.ToString();
            _chartDistribution.Font = new Font("Consolas", 10F);
            _chartDistribution.ForeColor = System.Drawing.Color.FromArgb(0, 120, 215);
        }

        /// <summary>
        /// Raises the StatusChanged event.
        /// </summary>
        protected virtual void OnStatusChanged(StatusChangedEventArgs e)
        {
            StatusChanged?.Invoke(this, e);
        }
    }

    /// <summary>
    /// Simple chart control for displaying data visualization.
    /// </summary>
    public class Chart : Panel
    {
        public string Text { get; set; } = "";
    }
}