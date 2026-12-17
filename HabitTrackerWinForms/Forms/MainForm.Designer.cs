#nullable disable
namespace HabitTrackerWinForms;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        pnlSidebar = new Panel();
        flowLegend = new FlowLayoutPanel();
        pnlSidebarBottom = new Panel();
        btnTheme = new ThemeToggleButton();
        btnLogout = new Button();
        pnlSidebarTop = new Panel();
        lblUser = new Label();
        donutChart = new DonutChart();
        lblDonutCaption = new Label();
        pnlContent = new Panel();
        pnlPages = new Panel();
        pnlPageHabits = new Panel();
        flowHabits = new HabitListPanel();
        pnlBannerWrap = new Panel();
        pnlBanner = new Panel();
        lblBanner = new Label();
        pnlPageLogs = new Panel();
        lblLogsInfo = new Label();
        pnlPageStats = new Panel();
        lblStatsInfo = new Label();
        pnlTabs = new Panel();
        btnTabHabits = new Button();
        btnTabLogs = new Button();
        btnTabStats = new Button();
        pnlHeader = new Panel();
        lblTitle = new Label();
        lblDate = new Label();
        btnAddHabit = new Button();
        pnlSidebar.SuspendLayout();
        pnlSidebarBottom.SuspendLayout();
        pnlSidebarTop.SuspendLayout();
        pnlContent.SuspendLayout();
        pnlPages.SuspendLayout();
        pnlPageHabits.SuspendLayout();
        pnlBannerWrap.SuspendLayout();
        pnlBanner.SuspendLayout();
        pnlPageLogs.SuspendLayout();
        pnlPageStats.SuspendLayout();
        pnlTabs.SuspendLayout();
        pnlHeader.SuspendLayout();
        SuspendLayout();
        // 
        // pnlSidebar
        // 
        pnlSidebar.Controls.Add(flowLegend);
        pnlSidebar.Controls.Add(pnlSidebarBottom);
        pnlSidebar.Controls.Add(pnlSidebarTop);
        pnlSidebar.Dock = DockStyle.Left;
        pnlSidebar.Name = "pnlSidebar";
        pnlSidebar.Size = new Size(280, 700);
        pnlSidebar.TabIndex = 1;
        pnlSidebar.Tag = "sidebar";
        // 
        // flowLegend
        // 
        flowLegend.AutoScroll = true;
        flowLegend.Dock = DockStyle.Fill;
        flowLegend.FlowDirection = FlowDirection.TopDown;
        flowLegend.Name = "flowLegend";
        flowLegend.Padding = new Padding(24, 4, 24, 4);
        flowLegend.Size = new Size(280, 280);
        flowLegend.TabIndex = 2;
        flowLegend.Tag = "sidebar";
        flowLegend.WrapContents = false;
        flowLegend.ClientSizeChanged += flowLegend_ClientSizeChanged;
        // 
        // pnlSidebarBottom
        // 
        pnlSidebarBottom.Controls.Add(btnTheme);
        pnlSidebarBottom.Controls.Add(btnLogout);
        pnlSidebarBottom.Dock = DockStyle.Bottom;
        pnlSidebarBottom.Location = new Point(0, 584);
        pnlSidebarBottom.Name = "pnlSidebarBottom";
        pnlSidebarBottom.Size = new Size(280, 116);
        pnlSidebarBottom.TabIndex = 1;
        pnlSidebarBottom.Tag = "sidebar";
        // 
        // btnTheme
        // 
        btnTheme.Location = new Point(24, 10);
        btnTheme.Name = "btnTheme";
        btnTheme.Size = new Size(232, 42);
        btnTheme.TabIndex = 0;
        // 
        // btnLogout
        // 
        btnLogout.Location = new Point(24, 62);
        btnLogout.Name = "btnLogout";
        btnLogout.Size = new Size(232, 42);
        btnLogout.TabIndex = 1;
        btnLogout.Text = "Log out";
        btnLogout.Click += btnLogout_Click;
        // 
        // pnlSidebarTop
        // 
        pnlSidebarTop.Controls.Add(lblUser);
        pnlSidebarTop.Controls.Add(donutChart);
        pnlSidebarTop.Controls.Add(lblDonutCaption);
        pnlSidebarTop.Dock = DockStyle.Top;
        pnlSidebarTop.Name = "pnlSidebarTop";
        pnlSidebarTop.Size = new Size(280, 316);
        pnlSidebarTop.TabIndex = 0;
        pnlSidebarTop.Tag = "sidebar";
        // 
        // lblUser
        // 
        lblUser.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
        lblUser.Location = new Point(0, 24);
        lblUser.Name = "lblUser";
        lblUser.Size = new Size(280, 28);
        lblUser.TabIndex = 0;
        lblUser.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // donutChart
        // 
        donutChart.Location = new Point(40, 66);
        donutChart.Name = "donutChart";
        donutChart.Size = new Size(200, 200);
        donutChart.TabIndex = 1;
        // 
        // lblDonutCaption
        // 
        lblDonutCaption.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
        lblDonutCaption.Location = new Point(0, 276);
        lblDonutCaption.Name = "lblDonutCaption";
        lblDonutCaption.Size = new Size(280, 24);
        lblDonutCaption.TabIndex = 2;
        lblDonutCaption.Tag = "muted";
        lblDonutCaption.Text = "Share of logs by habit";
        lblDonutCaption.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // pnlContent
        // 
        pnlContent.Controls.Add(pnlPages);
        pnlContent.Controls.Add(pnlTabs);
        pnlContent.Controls.Add(pnlHeader);
        pnlContent.Dock = DockStyle.Fill;
        pnlContent.Location = new Point(280, 0);
        pnlContent.Name = "pnlContent";
        pnlContent.Padding = new Padding(36, 28, 36, 24);
        pnlContent.Size = new Size(820, 700);
        pnlContent.TabIndex = 0;
        // 
        // pnlPages
        // 
        pnlPages.Controls.Add(pnlPageHabits);
        pnlPages.Controls.Add(pnlPageLogs);
        pnlPages.Controls.Add(pnlPageStats);
        pnlPages.Dock = DockStyle.Fill;
        pnlPages.Name = "pnlPages";
        pnlPages.Size = new Size(748, 504);
        pnlPages.TabIndex = 2;
        // 
        // pnlPageHabits
        // 
        pnlPageHabits.Controls.Add(flowHabits);
        pnlPageHabits.Controls.Add(pnlBannerWrap);
        pnlPageHabits.Dock = DockStyle.Fill;
        pnlPageHabits.Name = "pnlPageHabits";
        pnlPageHabits.Size = new Size(748, 504);
        pnlPageHabits.TabIndex = 0;
        // 
        // flowHabits
        // 
        flowHabits.AutoScroll = true;
        flowHabits.Dock = DockStyle.Fill;
        flowHabits.Name = "flowHabits";
        flowHabits.Size = new Size(748, 428);
        flowHabits.TabIndex = 1;
        flowHabits.ClientSizeChanged += flowHabits_ClientSizeChanged;
        // 
        // pnlBannerWrap
        // 
        pnlBannerWrap.Controls.Add(pnlBanner);
        pnlBannerWrap.Dock = DockStyle.Top;
        pnlBannerWrap.Name = "pnlBannerWrap";
        pnlBannerWrap.Padding = new Padding(0, 0, 0, 12);
        pnlBannerWrap.Size = new Size(748, 76);
        pnlBannerWrap.TabIndex = 0;
        // 
        // pnlBanner
        // 
        pnlBanner.Controls.Add(lblBanner);
        pnlBanner.Dock = DockStyle.Fill;
        pnlBanner.Name = "pnlBanner";
        pnlBanner.Padding = new Padding(18, 0, 18, 0);
        pnlBanner.Size = new Size(748, 64);
        pnlBanner.TabIndex = 0;
        pnlBanner.Tag = "banner";
        // 
        // lblBanner
        // 
        lblBanner.Dock = DockStyle.Fill;
        lblBanner.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
        lblBanner.Name = "lblBanner";
        lblBanner.Size = new Size(712, 64);
        lblBanner.TabIndex = 0;
        lblBanner.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // pnlPageLogs
        // 
        pnlPageLogs.Controls.Add(lblLogsInfo);
        pnlPageLogs.Dock = DockStyle.Fill;
        pnlPageLogs.Name = "pnlPageLogs";
        pnlPageLogs.Size = new Size(748, 504);
        pnlPageLogs.TabIndex = 1;
        pnlPageLogs.Visible = false;
        // 
        // lblLogsInfo
        // 
        lblLogsInfo.AutoSize = true;
        lblLogsInfo.Location = new Point(2, 8);
        lblLogsInfo.Name = "lblLogsInfo";
        lblLogsInfo.Size = new Size(420, 23);
        lblLogsInfo.TabIndex = 0;
        lblLogsInfo.Tag = "muted";
        lblLogsInfo.Text = "Daily log-ins per habit, with optional notes. Coming soon.";
        // 
        // pnlPageStats
        // 
        pnlPageStats.Controls.Add(lblStatsInfo);
        pnlPageStats.Dock = DockStyle.Fill;
        pnlPageStats.Name = "pnlPageStats";
        pnlPageStats.Size = new Size(748, 504);
        pnlPageStats.TabIndex = 2;
        pnlPageStats.Visible = false;
        // 
        // lblStatsInfo
        // 
        lblStatsInfo.AutoSize = true;
        lblStatsInfo.Location = new Point(2, 8);
        lblStatsInfo.Name = "lblStatsInfo";
        lblStatsInfo.Size = new Size(480, 23);
        lblStatsInfo.TabIndex = 0;
        lblStatsInfo.Tag = "muted";
        lblStatsInfo.Text = "Your full history. Click a day to read its journal. Coming soon.";
        // 
        // pnlTabs
        // 
        pnlTabs.Controls.Add(btnTabHabits);
        pnlTabs.Controls.Add(btnTabLogs);
        pnlTabs.Controls.Add(btnTabStats);
        pnlTabs.Dock = DockStyle.Top;
        pnlTabs.Name = "pnlTabs";
        pnlTabs.Size = new Size(748, 56);
        pnlTabs.TabIndex = 1;
        // 
        // btnTabHabits
        // 
        btnTabHabits.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
        btnTabHabits.Location = new Point(0, 0);
        btnTabHabits.Name = "btnTabHabits";
        btnTabHabits.Size = new Size(120, 40);
        btnTabHabits.TabIndex = 0;
        btnTabHabits.Text = "Habits";
        btnTabHabits.Click += Tab_Click;
        // 
        // btnTabLogs
        // 
        btnTabLogs.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
        btnTabLogs.Location = new Point(128, 0);
        btnTabLogs.Name = "btnTabLogs";
        btnTabLogs.Size = new Size(120, 40);
        btnTabLogs.TabIndex = 1;
        btnTabLogs.Text = "Logs";
        btnTabLogs.Click += Tab_Click;
        // 
        // btnTabStats
        // 
        btnTabStats.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
        btnTabStats.Location = new Point(256, 0);
        btnTabStats.Name = "btnTabStats";
        btnTabStats.Size = new Size(120, 40);
        btnTabStats.TabIndex = 2;
        btnTabStats.Text = "Stats";
        btnTabStats.Click += Tab_Click;
        // 
        // pnlHeader
        // 
        pnlHeader.Controls.Add(lblTitle);
        pnlHeader.Controls.Add(lblDate);
        pnlHeader.Controls.Add(btnAddHabit);
        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.Name = "pnlHeader";
        pnlHeader.Size = new Size(748, 84);
        pnlHeader.TabIndex = 0;
        // 
        // lblTitle
        // 
        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI Semibold", 22F, FontStyle.Regular, GraphicsUnit.Point, 0);
        lblTitle.Location = new Point(0, 0);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(180, 41);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "Your habits";
        // 
        // lblDate
        // 
        lblDate.AutoSize = true;
        lblDate.Location = new Point(2, 52);
        lblDate.Name = "lblDate";
        lblDate.Size = new Size(50, 23);
        lblDate.TabIndex = 1;
        lblDate.Tag = "muted";
        // 
        // btnAddHabit
        // 
        btnAddHabit.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnAddHabit.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
        btnAddHabit.Location = new Point(598, 4);
        btnAddHabit.Name = "btnAddHabit";
        btnAddHabit.Size = new Size(150, 42);
        btnAddHabit.TabIndex = 2;
        btnAddHabit.Tag = "primary";
        btnAddHabit.Text = "+  Add habit";
        btnAddHabit.Click += btnAddHabit_Click;
        // 
        // MainForm
        // 
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(1100, 700);
        Controls.Add(pnlContent);
        Controls.Add(pnlSidebar);
        MinimumSize = new Size(940, 620);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Habit Tracker";
        pnlSidebar.ResumeLayout(false);
        pnlSidebarBottom.ResumeLayout(false);
        pnlSidebarTop.ResumeLayout(false);
        pnlContent.ResumeLayout(false);
        pnlPages.ResumeLayout(false);
        pnlPageHabits.ResumeLayout(false);
        pnlBannerWrap.ResumeLayout(false);
        pnlBanner.ResumeLayout(false);
        pnlPageLogs.ResumeLayout(false);
        pnlPageLogs.PerformLayout();
        pnlPageStats.ResumeLayout(false);
        pnlPageStats.PerformLayout();
        pnlTabs.ResumeLayout(false);
        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        ResumeLayout(false);
    }

    private Panel pnlSidebar;
    private FlowLayoutPanel flowLegend;
    private Panel pnlSidebarBottom;
    private ThemeToggleButton btnTheme;
    private Button btnLogout;
    private Panel pnlSidebarTop;
    private Label lblUser;
    private DonutChart donutChart;
    private Label lblDonutCaption;
    private Panel pnlContent;
    private Panel pnlPages;
    private Panel pnlPageHabits;
    private HabitListPanel flowHabits;
    private Panel pnlBannerWrap;
    private Panel pnlBanner;
    private Label lblBanner;
    private Panel pnlPageLogs;
    private Label lblLogsInfo;
    private Panel pnlPageStats;
    private Label lblStatsInfo;
    private Panel pnlTabs;
    private Button btnTabHabits;
    private Button btnTabLogs;
    private Button btnTabStats;
    private Panel pnlHeader;
    private Label lblTitle;
    private Label lblDate;
    private Button btnAddHabit;
}
