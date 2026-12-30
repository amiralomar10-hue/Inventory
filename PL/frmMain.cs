using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using BLL.Models;

namespace PL
{
    public partial class frmMain : Form
    {
        // Role names exactly as stored in the Roles table
        private const string RoleGM = "GeneralManager";
        private const string RoleBM = "BranchManager";
        private const string RoleWarehouse = "WarehouseClerk";
        private const string RoleSales = "SalesStaff";

        private const string ClockFormat = "ddd, dd MMM yyyy  HH:mm:ss";

        // The logged-in user. A child screen can read them with: ((frmMain)this.ParentForm).CurrentUserID
        public int CurrentUserID { get; private set; }
        public string CurrentUserName { get; private set; }
        public string CurrentRole { get; private set; }
        public string CurrentBranchName { get; private set; }

        // Raised when the user chooses Log out (the login form can show itself again)
        public event EventHandler LoggedOut;

        private readonly List<NavDefinition> _definitions = BuildDefinitions();
        private readonly List<NavItemControl> _navItems = new List<NavItemControl>();
        private readonly bool _hasIconFont;
        private readonly string _initials;

        private Panel _dashboard;
        private Control _currentContent;
        private bool _loggedOut;
        private bool _syncingNavWidths;
        private bool _lockingBounds;

        private System.Windows.Forms.Panel _navScrollTrack;
        private System.Windows.Forms.Panel _navScrollThumb;
        private System.Windows.Forms.Timer _navScrollHideTimer;
        private bool _draggingThumb;
        private int _thumbDragStartY;
        private int _scrollStartValue;

        private Label _lblSalesToday;
        private Label _lblPurchasesToday;
        private Label _lblLowStock;
        private Label _lblPendingTransfers;

        // Used by the Visual Studio designer only
        public frmMain() : this(0, "Preview User", RoleGM, "Preview Branch")
        {
        }

        public frmMain(int userID, string fullName, string roleName, string branchName)
        {
            InitializeComponent();

            DoubleBuffered = true;

            CurrentUserID = userID;
            CurrentUserName = string.IsNullOrWhiteSpace(fullName) ? "User" : fullName.Trim();
            CurrentRole = roleName ?? string.Empty;
            CurrentBranchName = string.IsNullOrWhiteSpace(branchName) ? "All Branches" : branchName.Trim();

            _hasIconFont = IsFontInstalled("Segoe MDL2 Assets");
            _initials = GetInitials(CurrentUserName);

            lblPageTitle.AutoEllipsis = true;
            lblBranch.AutoEllipsis = true;
            pnlContent.AutoScroll = false;

            lblUserName.Text = CurrentUserName;
            lblUserRole.Text = DisplayRole(CurrentRole);
            lblBranch.Text = CurrentBranchName;
            lblClock.Text = DateTime.Now.ToString(ClockFormat, CultureInfo.InvariantCulture);

            ConfigureLogoutButton();
            ConfigureNavigationScroll();

            Load += frmMain_Load;
            Shown += (s, e) => SyncDashboardLayout();
            Resize += (s, e) => SyncDashboardLayout();
            FormClosing += frmMain_FormClosing;
            FormClosed += frmMain_FormClosed;
            tmrClock.Tick += tmrClock_Tick;
            btnLogout.Click += btnLogout_Click;
            pnlAvatar.Paint += pnlAvatar_Paint;
            pnlHeader.Paint += pnlHeader_Paint;
            pnlHeader.Resize += (s, e) => pnlHeader.Invalidate();
            flowNav.SizeChanged += (s, e) =>
            {
                SyncNavItemWidths();
                PositionNavTrack();
                SyncNavThumb();
            };
        }

        protected override void SetBoundsCore(int x, int y, int width, int height, BoundsSpecified specified)
        {
            if (_lockingBounds && this.WindowState == FormWindowState.Normal)
            {
                specified &= ~(BoundsSpecified.Width | BoundsSpecified.Height);
            }

            base.SetBoundsCore(x, y, width, height, specified);
        }

        /* ============================ MENU DEFINITION ============================ */
        private static List<NavDefinition> BuildDefinitions()
        {
            string[] everyone = null;
            string[] sales = { RoleGM, RoleBM, RoleSales };
            string[] stock = { RoleGM, RoleBM, RoleWarehouse };
            string[] admin = { RoleGM };

            return new List<NavDefinition>
            {
                new NavDefinition("dashboard",   "Dashboard",         "\uE80F", "",               null,             null,                  everyone),

                new NavDefinition("sales",       "Sales",             "\uE7BF", "OPERATIONS",     "Sales",          "frmSales",            sales),
                new NavDefinition("returns",     "Sale Returns",      "\uE7A7", "OPERATIONS",     "Returns",        "frmSaleReturns",      sales),
                new NavDefinition("purchases",   "Purchases",         "\uE719", "OPERATIONS",     "Purchases",      "frmPurchases",        stock),
                new NavDefinition("inventory",   "Inventory",         "\uE7B8", "OPERATIONS",     "Inventory",      "frmBranchInventory",  stock),
                new NavDefinition("transfers",   "Branch Transfers",  "\uE8AB", "OPERATIONS",     "Transfers",      "frmBranchTransfers",  stock),
                new NavDefinition("adjustments", "Stock Adjustments", "\uE70F", "OPERATIONS",     "Adjustments",    "frmStockAdjustments", stock),

                new NavDefinition("products",    "Products",          "\uE8EC", "CATALOG",        "Products",       "frmProducts",         stock),
                new NavDefinition("categories",  "Categories",        "\uE71C", "CATALOG",        "Categories",     "frmCategories",       stock),
                new NavDefinition("suppliers",   "Suppliers",         "\uE716", "CATALOG",        "Suppliers",      "frmSuppliers",        stock),

                new NavDefinition("users",       "Users",             "\uE77B", "ADMINISTRATION", "Users",          "frmUsers",            admin),
                new NavDefinition("roles",       "Roles",             "\uE72E", "ADMINISTRATION", "Roles",          "frmRoles",            admin),
                new NavDefinition("branches",    "Branches",          "\uE81D", "ADMINISTRATION", "Branches",       "frmBranches",         admin),
                new NavDefinition("transactions", "Inventory Transactions", "\uE71D", "ADMINISTRATION", "Logs", "frmInventoryTransactions", admin),
                new NavDefinition("auditlog",     "Audit Log",              "\uE81C", "ADMINISTRATION", "Logs", "frmAuditLog",              admin),
                new NavDefinition("errorlog",     "Error Log",              "\uE7BA", "ADMINISTRATION", "Logs", "frmErrorLog",              admin),
            };
        }

        private string GetRequiredPermission(string key)
        {
            switch (key)
            {
                case "dashboard": return PermissionCodes.ViewDashboard;
                case "sales": return PermissionCodes.SalesView;
                case "returns": return PermissionCodes.SalesReturnView;
                case "purchases": return PermissionCodes.PurchasesView;
                case "inventory": return PermissionCodes.InventoryView;
                case "transfers": return PermissionCodes.TransfersView;
                case "adjustments": return PermissionCodes.InventoryAdjust;
                case "products": return PermissionCodes.CatalogView;
                case "categories": return PermissionCodes.CatalogView;
                case "suppliers": return PermissionCodes.CatalogView;
                case "users": return PermissionCodes.AdminManage;
                case "roles": return PermissionCodes.AdminManage;
                case "branches": return PermissionCodes.AdminManage;
                case "transactions": return PermissionCodes.LogsView;
                case "auditlog": return PermissionCodes.LogsView;
                case "errorlog": return PermissionCodes.LogsView;
                default: return null;
            }
        }

        private bool CanAccess(NavDefinition definition)
        {
            if (definition == null)
                return false;

            if (clsGlobalSession.IsLoggedIn)
            {
                string permission = GetRequiredPermission(definition.Key);
                if (!string.IsNullOrEmpty(permission))
                    return clsGlobalSession.HasPermission(permission);
            }

            if (definition.Roles == null || definition.Roles.Length == 0)
                return true;

            if (clsGlobalSession.IsLoggedIn && Enum.IsDefined(typeof(RoleIds), clsGlobalSession.RoleID))
            {
                string sessionRole = ((RoleIds)clsGlobalSession.RoleID).ToString();
                return definition.Roles.Any(r => r.Equals(sessionRole, StringComparison.OrdinalIgnoreCase));
            }

            string role = (CurrentRole ?? string.Empty).Replace(" ", string.Empty);
            return definition.Roles.Any(r => r.Equals(role, StringComparison.OrdinalIgnoreCase));
        }

        private bool CanAccess(string key)
        {
            NavDefinition definition = _definitions.FirstOrDefault(d => d.Key == key);
            return definition != null && CanAccess(definition);
        }

        /* ============================ FORM EVENTS ============================ */

        private void frmMain_Load(object sender, EventArgs e)
        {
            BuildNavigation();
            ConfigureOverlayScrollbar();
            ShowNavScrollbar();
            ShowSection("dashboard");
            tmrClock.Start();
        }

        private void tmrClock_Tick(object sender, EventArgs e)
        {
            lblClock.Text = DateTime.Now.ToString(ClockFormat, CultureInfo.InvariantCulture);
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult answer = MessageBox.Show("Do you want to log out?", "Log out",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (answer != DialogResult.Yes)
            {
                return;
            }

            _loggedOut = true;
            clsGlobalSession.Clear();
            LoggedOut?.Invoke(this, EventArgs.Empty);
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void frmMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (_loggedOut || e.CloseReason != CloseReason.UserClosing)
            {
                return;
            }

            DialogResult answer = MessageBox.Show("Do you want to exit the application?", "Exit",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (answer != DialogResult.Yes)
            {
                e.Cancel = true;
            }
        }

        private void frmMain_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (!_loggedOut)
            {
                Application.Exit();
            }
        }

        /* ============================ NAVIGATION ============================ */

        private void ConfigureNavigationScroll()
        {
            pnlSidebar.AutoScroll = false;

            flowNav.Dock = DockStyle.Fill;
            flowNav.FlowDirection = FlowDirection.TopDown;
            flowNav.WrapContents = false;
            flowNav.AutoSize = false;
            flowNav.AutoScroll = true;
            flowNav.Padding = new Padding(0, 8, 0, 16);
            flowNav.HorizontalScroll.Enabled = false;
            flowNav.HorizontalScroll.Visible = false;
            flowNav.VerticalScroll.Enabled = true;
        }

        private void ConfigureOverlayScrollbar()
        {
            if (_navScrollTrack != null)
            {
                PositionNavTrack();
                SyncNavThumb();
                return;
            }

            _navScrollTrack = new System.Windows.Forms.Panel
            {
                Width = 6,
                BackColor = Color.Transparent,
                Visible = false
            };

            _navScrollThumb = new System.Windows.Forms.Panel
            {
                Width = 6,
                Height = 48,
                Left = 0,
                Top = 0,
                BackColor = Color.FromArgb(55, 65, 81),
                Cursor = Cursors.Hand
            };

            _navScrollTrack.Controls.Add(_navScrollThumb);
            pnlSidebar.Controls.Add(_navScrollTrack);
            _navScrollTrack.BringToFront();

            _navScrollHideTimer = new System.Windows.Forms.Timer { Interval = 900 };
            _navScrollHideTimer.Tick += (s, e) =>
            {
                if (!_draggingThumb && !_navScrollTrack.ClientRectangle.Contains(_navScrollTrack.PointToClient(Cursor.Position)))
                {
                    _navScrollTrack.Visible = false;
                    _navScrollHideTimer.Stop();
                }
            };

            flowNav.MouseEnter += (s, e) => ShowNavScrollbar();
            flowNav.MouseLeave += (s, e) => ScheduleHideNavScrollbar();
            flowNav.Scroll += (s, e) => { SyncNavThumb(); ShowNavScrollbar(); };
            flowNav.MouseWheel += (s, e) => { SyncNavThumb(); ShowNavScrollbar(); };

            _navScrollTrack.MouseEnter += (s, e) =>
            {
                _navScrollHideTimer.Stop();
                _navScrollThumb.BackColor = Color.FromArgb(107, 114, 128);
            };
            _navScrollTrack.MouseLeave += (s, e) =>
            {
                _navScrollThumb.BackColor = Color.FromArgb(55, 65, 81);
                ScheduleHideNavScrollbar();
            };

            _navScrollThumb.MouseDown += (s, e) =>
            {
                if (e.Button != MouseButtons.Left) return;
                _draggingThumb = true;
                _thumbDragStartY = e.Y;
                _scrollStartValue = flowNav.VerticalScroll.Value;
                _navScrollHideTimer.Stop();
            };

            _navScrollThumb.MouseMove += (s, e) =>
            {
                if (!_draggingThumb) return;
                int maxScroll = Math.Max(1, flowNav.VerticalScroll.Maximum - flowNav.VerticalScroll.LargeChange);
                int trackRange = Math.Max(1, _navScrollTrack.Height - _navScrollThumb.Height);
                int deltaY = e.Y - _thumbDragStartY;
                int newScroll = _scrollStartValue + (deltaY * maxScroll / trackRange);
                newScroll = Math.Max(0, Math.Min(maxScroll, newScroll));
                flowNav.VerticalScroll.Value = newScroll;
                flowNav.PerformLayout();
                SyncNavThumb();
            };

            _navScrollThumb.MouseUp += (s, e) =>
            {
                _draggingThumb = false;
                ScheduleHideNavScrollbar();
            };

            PositionNavTrack();
        }

        private void PositionNavTrack()
        {
            if (_navScrollTrack == null) return;
            int top = pnlLogo.Bottom;
            int bottom = pnlUser.Top;
            _navScrollTrack.Location = new Point(pnlSidebar.Width - _navScrollTrack.Width - 2, top);
            _navScrollTrack.Height = Math.Max(40, bottom - top);
        }

        private void ShowNavScrollbar()
        {
            if (_navScrollTrack == null) return;
            bool needsScroll = flowNav.DisplayRectangle.Height > flowNav.ClientSize.Height;
            PositionNavTrack();
            SyncNavThumb();
            _navScrollTrack.Visible = needsScroll;
            if (needsScroll)
            {
                _navScrollTrack.BringToFront();
                ScheduleHideNavScrollbar();
            }
        }

        private void ScheduleHideNavScrollbar()
        {
            if (_navScrollHideTimer == null || _draggingThumb) return;
            _navScrollHideTimer.Stop();
            _navScrollHideTimer.Start();
        }

        private void SyncNavThumb()
        {
            if (_navScrollTrack == null || _navScrollThumb == null) return;
            int contentH = flowNav.DisplayRectangle.Height;
            int viewH = flowNav.ClientSize.Height;
            if (contentH <= viewH || viewH <= 0)
            {
                _navScrollTrack.Visible = false;
                return;
            }

            int trackH = _navScrollTrack.Height;
            int thumbH = Math.Max(28, (int)((double)viewH / contentH * trackH));
            int maxThumbTop = Math.Max(0, trackH - thumbH);
            int maxScroll = Math.Max(1, contentH - viewH);
            int scrollVal = Math.Abs(flowNav.AutoScrollPosition.Y);
            int thumbTop = (int)((double)scrollVal / maxScroll * maxThumbTop);

            _navScrollThumb.Height = thumbH;
            _navScrollThumb.Top = Math.Min(maxThumbTop, Math.Max(0, thumbTop));
        }

        private int GetNavItemWidth()
        {
            return Math.Max(120, flowNav.ClientSize.Width - 6);
        }

        private void SyncNavItemWidths()
        {
            if (_syncingNavWidths || flowNav.Controls.Count == 0)
            {
                return;
            }

            _syncingNavWidths = true;
            try
            {
                int width = GetNavItemWidth();
                flowNav.SuspendLayout();

                foreach (Control ctrl in flowNav.Controls)
                {
                    if (ctrl.Width != width)
                    {
                        ctrl.Width = width;
                    }
                }

                flowNav.ResumeLayout();
            }
            finally
            {
                _syncingNavWidths = false;
            }
        }

        private void BuildNavigation()
        {
            flowNav.SuspendLayout();
            flowNav.Controls.Clear();
            _navItems.Clear();

            string lastSection = null;
            List<NavItemControl> sectionItems = null;
            int itemWidth = GetNavItemWidth();

            foreach (NavDefinition definition in _definitions)
            {
                if (!CanAccess(definition))
                {
                    continue;
                }

                if (definition.Section != lastSection)
                {
                    lastSection = definition.Section;
                    sectionItems = new List<NavItemControl>();

                    if (definition.Section.Length > 0)
                    {
                        flowNav.Controls.Add(CreateSectionHeader(definition.Section, sectionItems, itemWidth));
                    }
                }

                NavItemControl item = new NavItemControl(definition.Key, definition.Title, definition.Glyph, _hasIconFont);
                item.Width = itemWidth;
                item.Click += NavItem_Click;

                sectionItems.Add(item);
                _navItems.Add(item);
                flowNav.Controls.Add(item);
            }

            flowNav.ResumeLayout(true);
            flowNav.PerformLayout();
            SyncNavItemWidths();
            ShowNavScrollbar();
        }

        private Control CreateSectionHeader(string text, List<NavItemControl> items, int width)
        {
            Label header = new Label();
            header.AutoSize = false;
            header.Width = width;
            header.Height = 30;
            header.Margin = new Padding(0, 10, 0, 0);
            header.Padding = new Padding(20, 0, 0, 0);
            header.TextAlign = ContentAlignment.MiddleLeft;
            header.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            header.ForeColor = UiTheme.TextSection;
            header.BackColor = UiTheme.SidebarBack;
            header.Cursor = Cursors.Hand;
            header.Text = text + "  \u25BE";

            bool expanded = true;

            header.Click += (s, e) =>
            {
                expanded = !expanded;

                flowNav.SuspendLayout();
                foreach (NavItemControl item in items)
                {
                    item.Visible = expanded;
                }
                flowNav.ResumeLayout(true);

                header.Text = text + (expanded ? "  \u25BE" : "  \u25B8");
                SyncNavItemWidths();
                ShowNavScrollbar();
            };

            return header;
        }

        private void NavItem_Click(object sender, EventArgs e)
        {
            ShowSection(((NavItemControl)sender).Key);
        }

        private void ShowSection(string key)
        {
            NavDefinition definition = _definitions.FirstOrDefault(d => d.Key == key);

            if (definition == null || !CanAccess(definition))
            {
                return;
            }

            foreach (NavItemControl item in _navItems)
            {
                item.Selected = (item.Key == key);
            }

            lblPageTitle.Text = definition.Title;

            if (key == "dashboard")
            {
                Panel dash = GetDashboard();
                SetContent(dash);
                dash.Invalidate(true);
                SyncDashboardLayout();
                RefreshDashboard();
            }
            else
            {
                SetContent(CreateScreen(definition));
            }
        }

        private Control CreateScreen(NavDefinition definition)
        {
            Type screenType = typeof(frmMain).Assembly.GetType(
                typeof(frmMain).Namespace + "." + definition.SubFolder + "." + definition.TypeName);

            if (screenType == null || !typeof(Control).IsAssignableFrom(screenType))
            {
                return BuildPlaceholder(definition.Title, definition.TypeName);
            }

            try
            {
                return (Control)Activator.CreateInstance(screenType);
            }
            catch (System.Reflection.TargetInvocationException ex) when (ex.InnerException is UnauthorizedAccessException uae)
            {
                MessageBox.Show(uae.Message, "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return BuildPlaceholder(definition.Title, definition.TypeName);
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(ex.Message, "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return BuildPlaceholder(definition.Title, definition.TypeName);
            }
            catch (Exception ex)
            {
                Exception cause = ex.InnerException ?? ex;
                MessageBox.Show("The screen \"" + definition.Title + "\" could not be opened." + Environment.NewLine + cause.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                return BuildPlaceholder(definition.Title, definition.TypeName);
            }
        }

        private void SetContent(Control content)
        {
            Control old = _currentContent;
            Size previousSize = this.Size;
            FormWindowState previousState = this.WindowState;

            _lockingBounds = true;
            try
            {
                pnlMain.SuspendLayout();
                pnlContent.SuspendLayout();
                pnlContent.Controls.Clear();

                if (old != null && old != _dashboard)
                {
                    Form oldForm = old as Form;

                    if (oldForm != null)
                    {
                        oldForm.Close();
                    }
                    else
                    {
                        old.Dispose();
                    }
                }

                Form newForm = content as Form;

                if (newForm != null)
                {
                    newForm.TopLevel = false;
                    newForm.FormBorderStyle = FormBorderStyle.None;
                    newForm.MinimumSize = Size.Empty;
                    newForm.MaximumSize = Size.Empty;
                    newForm.AutoScaleMode = this.AutoScaleMode;
                }

                if (content != null)
                {
                    content.Dock = DockStyle.Fill;
                    pnlContent.Controls.Add(content);
                }

                _currentContent = content;

                pnlContent.ResumeLayout(true);
                pnlMain.ResumeLayout(true);

                if (newForm != null)
                {
                    try
                    {
                        newForm.Show();
                        newForm.Bounds = pnlContent.ClientRectangle;
                    }
                    catch (UnauthorizedAccessException ex)
                    {
                        MessageBox.Show(ex.Message, "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }

                if (this.WindowState == previousState && previousState == FormWindowState.Normal && this.Size != previousSize)
                {
                    this.Size = previousSize;
                }

                SyncDashboardLayout();
            }
            finally
            {
                _lockingBounds = false;
            }
        }

        private Control BuildPlaceholder(string title, string typeName)
        {
            Label placeholder = new Label();
            placeholder.Dock = DockStyle.Fill;
            placeholder.BackColor = UiTheme.ContentBack;
            placeholder.ForeColor = UiTheme.TextSub;
            placeholder.Font = new Font("Segoe UI", 11F);
            placeholder.TextAlign = ContentAlignment.MiddleCenter;
            placeholder.Text = title + Environment.NewLine + Environment.NewLine
                + "This screen is not available yet." + Environment.NewLine
                + "Create a form named \"" + typeName + "\" and it will open here automatically.";

            return placeholder;
        }

        /* ============================ DASHBOARD ============================ */

        private Panel GetDashboard()
        {
            if (_dashboard == null)
            {
                _dashboard = BuildDashboard();
            }

            return _dashboard;
        }

        public void SetDashboardValues(decimal salesToday, decimal purchasesToday, int lowStockItems, int pendingTransfers)
        {
            if (_lblSalesToday == null)
            {
                return;
            }

            _lblSalesToday.Text = salesToday.ToString("N2", CultureInfo.CurrentCulture);
            _lblPurchasesToday.Text = purchasesToday.ToString("N2", CultureInfo.CurrentCulture);
            _lblLowStock.Text = lowStockItems.ToString(CultureInfo.CurrentCulture);
            _lblPendingTransfers.Text = pendingTransfers.ToString(CultureInfo.CurrentCulture);
        }

        private void RefreshDashboard()
        {
        }

        private void SyncDashboardLayout()
        {
            if (_dashboard == null || !_dashboard.IsHandleCreated)
                return;

            int availableWidth = Math.Max(420, _dashboard.ClientSize.Width - _dashboard.Padding.Horizontal);
            int textMaxWidth = Math.Max(600, availableWidth);

            foreach (Control ctrl in _dashboard.Controls)
            {
                if (ctrl is Label lbl)
                {
                    lbl.MaximumSize = new Size(textMaxWidth, 0);
                }
                else if (ctrl is TableLayoutPanel tlp)
                {
                    tlp.Width = availableWidth;
                    tlp.PerformLayout();
                }
                else if (ctrl is FlowLayoutPanel flp)
                {
                    flp.MaximumSize = new Size(availableWidth, 0);
                    flp.PerformLayout();
                }
            }

            _dashboard.PerformLayout();
        }

        private Panel BuildDashboard()
        {
            FlowLayoutPanel root = new FlowLayoutPanel();
            root.FlowDirection = FlowDirection.TopDown;
            root.WrapContents = false;
            root.AutoScroll = true;
            root.Dock = DockStyle.Fill;
            root.BackColor = UiTheme.ContentBack;
            root.Padding = new Padding(32, 28, 32, 28);

            Label welcome = new Label();
            welcome.AutoSize = true;
            welcome.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            welcome.ForeColor = UiTheme.TextDark;
            welcome.Margin = new Padding(0, 0, 0, 2);
            welcome.Text = "Welcome, " + FirstName(CurrentUserName);

            Label subtitle = new Label();
            subtitle.AutoSize = true;
            subtitle.Font = new Font("Segoe UI", 10F);
            subtitle.ForeColor = UiTheme.TextSub;
            subtitle.Margin = new Padding(2, 0, 0, 24);
            subtitle.Text = DisplayRole(CurrentRole) + "   \u2022   " + CurrentBranchName;

            TableLayoutPanel cards = new TableLayoutPanel();
            cards.ColumnCount = 4;
            cards.RowCount = 1;
            cards.Height = 124;
            cards.Margin = new Padding(0, 0, 0, 28);
            cards.BackColor = Color.Transparent;

            for (int i = 0; i < 4; i++)
            {
                cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            }

            cards.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            cards.Controls.Add(CreateKpiCard("Today's sales", "Completed sale invoices", Color.FromArgb(59, 130, 246), out _lblSalesToday), 0, 0);
            cards.Controls.Add(CreateKpiCard("Today's purchases", "Purchase invoices", Color.FromArgb(16, 185, 129), out _lblPurchasesToday), 1, 0);
            cards.Controls.Add(CreateKpiCard("Low stock items", "At or below the reorder limit", Color.FromArgb(245, 158, 11), out _lblLowStock), 2, 0);
            cards.Controls.Add(CreateKpiCard("Pending transfers", "Waiting for approval", Color.FromArgb(139, 92, 246), out _lblPendingTransfers), 3, 0);

            Label quickTitle = new Label();
            quickTitle.AutoSize = true;
            quickTitle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            quickTitle.ForeColor = UiTheme.TextSub;
            quickTitle.Margin = new Padding(2, 0, 0, 10);
            quickTitle.Text = "QUICK ACCESS";

            FlowLayoutPanel quick = new FlowLayoutPanel();
            quick.AutoSize = true;
            quick.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            quick.WrapContents = true;
            quick.BackColor = Color.Transparent;
            quick.Margin = new Padding(0);

            AddQuickButton(quick, "Open Sales", "sales");
            AddQuickButton(quick, "Open Purchases", "purchases");
            AddQuickButton(quick, "Open Transfers", "transfers");
            AddQuickButton(quick, "Open Inventory", "inventory");
            AddQuickButton(quick, "Open Branches", "branches");

            root.Controls.Add(welcome);
            root.Controls.Add(subtitle);
            root.Controls.Add(cards);
            root.Controls.Add(quickTitle);
            root.Controls.Add(quick);

            root.SizeChanged += (s, e) => SyncDashboardLayout();
            root.VisibleChanged += (s, e) => { if (root.Visible) SyncDashboardLayout(); };

            _dashboard = root;
            SyncDashboardLayout();

            return root;
        }

        private Panel CreateKpiCard(string title, string hint, Color accent, out Label valueLabel)
        {
            Panel card = new Panel();
            card.Dock = DockStyle.Fill;
            card.BackColor = Color.White;
            card.Margin = new Padding(0, 0, 12, 0);
            card.Padding = new Padding(14, 14, 14, 10);

            card.Paint += (s, e) =>
            {
                using (Pen border = new Pen(UiTheme.Border))
                using (SolidBrush bar = new SolidBrush(accent))
                {
                    e.Graphics.DrawRectangle(border, 0, 0, card.Width - 1, card.Height - 1);
                    e.Graphics.FillRectangle(bar, 0, 0, card.Width, 4);
                }
            };

            TableLayoutPanel layout = new TableLayoutPanel();
            layout.Dock = DockStyle.Fill;
            layout.ColumnCount = 1;
            layout.RowCount = 3;
            layout.BackColor = Color.Transparent;
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            Label lblTitle = new Label();
            lblTitle.Dock = DockStyle.Fill;
            lblTitle.AutoEllipsis = true;
            lblTitle.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblTitle.ForeColor = UiTheme.TextSub;
            lblTitle.Text = title.ToUpperInvariant();

            Label lblValue = new Label();
            lblValue.Dock = DockStyle.Fill;
            lblValue.AutoEllipsis = true;
            lblValue.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblValue.ForeColor = UiTheme.TextDark;
            lblValue.TextAlign = ContentAlignment.MiddleLeft;
            lblValue.Text = "\u2014";

            Label lblHint = new Label();
            lblHint.Dock = DockStyle.Fill;
            lblHint.AutoEllipsis = true;
            lblHint.Font = new Font("Segoe UI", 8.25F);
            lblHint.ForeColor = UiTheme.TextSub;
            lblHint.Text = hint;

            layout.Controls.Add(lblTitle, 0, 0);
            layout.Controls.Add(lblValue, 0, 1);
            layout.Controls.Add(lblHint, 0, 2);

            card.Controls.Add(layout);

            valueLabel = lblValue;
            return card;
        }

        private void AddQuickButton(FlowLayoutPanel container, string text, string key)
        {
            if (!CanAccess(key))
            {
                return;
            }

            Button button = new Button();
            button.Text = text;
            button.Size = new Size(170, 40);
            button.Margin = new Padding(0, 0, 12, 0);
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.BackColor = UiTheme.Accent;
            button.ForeColor = Color.White;
            button.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            button.Cursor = Cursors.Hand;
            button.Click += (s, e) => ShowSection(key);

            container.Controls.Add(button);
        }

        /* ============================ PAINTING AND HELPERS ============================ */

        private void ConfigureLogoutButton()
        {
            btnLogout.Text = _hasIconFont ? "\uE7E8" : "Exit";
            if (_hasIconFont)
            {
                btnLogout.Font = new Font("Segoe MDL2 Assets", 11F);
            }
            toolTip.SetToolTip(btnLogout, "Log out");
        }

        private void pnlAvatar_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            using (SolidBrush circle = new SolidBrush(UiTheme.Accent))
            {
                e.Graphics.FillEllipse(circle, 0, 0, pnlAvatar.Width - 1, pnlAvatar.Height - 1);
            }

            using (Font font = new Font("Segoe UI", 10F, FontStyle.Bold))
            using (StringFormat format = new StringFormat())
            using (SolidBrush text = new SolidBrush(Color.White))
            {
                format.Alignment = StringAlignment.Center;
                format.LineAlignment = StringAlignment.Center;
                e.Graphics.DrawString(_initials, font, text, pnlAvatar.ClientRectangle, format);
            }
        }

        private void pnlHeader_Paint(object sender, PaintEventArgs e)
        {
            using (Pen border = new Pen(UiTheme.Border))
            {
                e.Graphics.DrawLine(border, 0, pnlHeader.Height - 1, pnlHeader.Width, pnlHeader.Height - 1);
            }
        }

        private void pnlContent_Paint(object sender, PaintEventArgs e)
        {
        }

        private static string DisplayRole(string roleName)
        {
            if (string.IsNullOrWhiteSpace(roleName))
                return "User";

            return Regex.Replace(roleName.Trim(), "([a-z])([A-Z])", "$1 $2");
        }

        private static string FirstName(string fullName)
        {
            if (string.IsNullOrWhiteSpace(fullName))
                return "User";

            string[] parts = fullName.Trim().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            return parts.Length > 0 ? parts[0] : fullName.Trim();
        }

        private static string GetInitials(string fullName)
        {
            if (string.IsNullOrWhiteSpace(fullName))
                return "U";

            string[] parts = fullName.Trim().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 1)
                return parts[0].Substring(0, 1).ToUpperInvariant();

            return (parts[0].Substring(0, 1) + parts[parts.Length - 1].Substring(0, 1)).ToUpperInvariant();
        }

        private static bool IsFontInstalled(string fontName)
        {
            try
            {
                using (var installed = new InstalledFontCollection())
                {
                    return installed.Families.Any(f => f.Name.Equals(fontName, StringComparison.OrdinalIgnoreCase));
                }
            }
            catch
            {
                return false;
            }
        }

        private sealed class NavDefinition
        {
            public string Key { get; }
            public string Title { get; }
            public string Glyph { get; }
            public string Section { get; }
            public string SubFolder { get; }
            public string TypeName { get; }
            public string[] Roles { get; }

            public NavDefinition(string key, string title, string glyph, string section, string subFolder, string typeName, string[] roles)
            {
                Key = key;
                Title = title;
                Glyph = glyph;
                Section = section ?? string.Empty;
                SubFolder = subFolder;
                TypeName = typeName;
                Roles = roles;
            }
        }

        private sealed class NavItemControl : Control
        {
            private readonly string _glyph;
            private readonly bool _hasIconFont;
            private bool _selected;
            private bool _hovered;

            public string Key { get; }
            public string Title { get; }

            public bool Selected
            {
                get => _selected;
                set
                {
                    if (_selected == value) return;
                    _selected = value;
                    Invalidate();
                }
            }

            public NavItemControl(string key, string title, string glyph, bool hasIconFont)
            {
                Key = key;
                Title = title;
                _glyph = glyph;
                _hasIconFont = hasIconFont;

                Height = 40;
                Cursor = Cursors.Hand;
                DoubleBuffered = true;
            }

            protected override void OnMouseEnter(EventArgs e)
            {
                base.OnMouseEnter(e);
                _hovered = true;
                Invalidate();
            }

            protected override void OnMouseLeave(EventArgs e)
            {
                base.OnMouseLeave(e);
                _hovered = false;
                Invalidate();
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                Color bg = _selected
                    ? Color.FromArgb(31, 41, 55)
                    : (_hovered ? Color.FromArgb(24, 33, 49) : UiTheme.SidebarBack);

                using (var brush = new SolidBrush(bg))
                {
                    e.Graphics.FillRectangle(brush, ClientRectangle);
                }

                if (_selected)
                {
                    using (var accent = new SolidBrush(UiTheme.Accent))
                    {
                        e.Graphics.FillRectangle(accent, 0, 6, 4, Height - 12);
                    }
                }

                Color fg = _selected ? Color.White : Color.FromArgb(209, 213, 219);

                if (_hasIconFont && !string.IsNullOrEmpty(_glyph))
                {
                    using (var iconFont = new Font("Segoe MDL2 Assets", 11F))
                    {
                        var iconRect = new Rectangle(18, 0, 24, Height);
                        TextRenderer.DrawText(e.Graphics, _glyph, iconFont, iconRect, fg,
                            TextFormatFlags.VerticalCenter | TextFormatFlags.HorizontalCenter);
                    }
                }

                using (var textFont = new Font("Segoe UI", 9.5F, _selected ? FontStyle.Bold : FontStyle.Regular))
                {
                    var textRect = new Rectangle(48, 0, Width - 56, Height);
                    TextRenderer.DrawText(e.Graphics, Title, textFont, textRect, fg,
                        TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
                }
            }
        }

        private static class UiTheme
        {
            public static readonly Color SidebarBack = Color.FromArgb(17, 24, 39);
            public static readonly Color ContentBack = Color.FromArgb(243, 244, 246);
            public static readonly Color Accent = Color.FromArgb(37, 99, 235);
            public static readonly Color Border = Color.FromArgb(229, 231, 235);
            public static readonly Color TextDark = Color.FromArgb(17, 24, 39);
            public static readonly Color TextSub = Color.FromArgb(107, 114, 128);
            public static readonly Color TextSection = Color.FromArgb(156, 163, 175);
        }
    }
}