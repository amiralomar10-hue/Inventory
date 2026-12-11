using ReaLTaiizor.Interface.Crown;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;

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

            lblUserName.Text = CurrentUserName;
            lblUserRole.Text = DisplayRole(CurrentRole);
            lblBranch.Text = CurrentBranchName;
            lblClock.Text = DateTime.Now.ToString(ClockFormat, CultureInfo.InvariantCulture);

            ConfigureLogoutButton();

            Load += frmMain_Load;
            FormClosing += frmMain_FormClosing;
            FormClosed += frmMain_FormClosed;
            tmrClock.Tick += tmrClock_Tick;
            btnLogout.Click += btnLogout_Click;
            pnlAvatar.Paint += pnlAvatar_Paint;
            pnlHeader.Paint += pnlHeader_Paint;
            pnlHeader.Resize += (s, e) => pnlHeader.Invalidate();
        }

        /* ============================ MENU DEFINITION ============================
           One place that defines every screen:
             Key       internal name
             Title     text shown in the menu and in the page header
             Glyph     icon from the "Segoe MDL2 Assets" font
             Section   group in the sidebar ("" = no group header)
             TypeName  class name of the form that is opened inside the content area.
                       If no form with that name exists yet, a placeholder is shown, and the
                       real screen appears automatically as soon as you create the form.
             Roles     roles allowed to see the item (null = everyone)
           NOTE: hiding a menu item is only convenience, NOT security. Enforce permissions in the BLL too. */
        private static List<NavDefinition> BuildDefinitions()
        {
            string[] everyone = null;
            string[] sales = { RoleGM, RoleBM, RoleSales };
            string[] stock = { RoleGM, RoleBM, RoleWarehouse };
            string[] admin = { RoleGM };

            return new List<NavDefinition>
            {
                new NavDefinition("dashboard",   "Dashboard",         "\uE80F", "",           null,    null,                  everyone),

                new NavDefinition("sales",       "Sales",             "\uE7BF", "OPERATIONS",  "Sales"   ,"frmSales",            sales),
                new NavDefinition("returns",     "Sale Returns",      "\uE7A7", "OPERATIONS",   "Returns"  ,"frmSaleReturns",      sales),
                new NavDefinition("purchases",   "Purchases",         "\uE719", "OPERATIONS",    "Purchases" ,"frmPurchases",        stock),
                new NavDefinition("inventory",   "Inventory",         "\uE7B8", "OPERATIONS",    "Inventory" ,"frmBranchInventory",  stock),
                new NavDefinition("transfers",   "Branch Transfers",  "\uE8AB", "OPERATIONS",    "Transfers" ,"frmBranchTransfers",  stock),
                new NavDefinition("adjustments", "Stock Adjustments", "\uE70F", "OPERATIONS",    "Adjustments" ,"frmStockAdjustments", stock),

                new NavDefinition("products",    "Products",          "\uE8EC", "CATALOG",        "Products","frmProducts",         stock),
                new NavDefinition("categories",  "Categories",        "\uE71C", "CATALOG",        "Categories","frmCategories",       stock),
                new NavDefinition("suppliers",   "Suppliers",         "\uE716", "CATALOG",        "Suppliers","frmSuppliers",        stock),

                new NavDefinition("users",       "Users",             "\uE77B", "ADMINISTRATION", "Users", "frmUsers",            admin),
                new NavDefinition("roles",       "Roles",             "\uE72E", "ADMINISTRATION", "Roles","frmRoles",            admin),
                new NavDefinition("branches",    "Branches",          "\uE81D", "ADMINISTRATION", "Branches","frmBranches",         admin),
                new NavDefinition("auditlog",    "Audit Log",         "\uE81C", "ADMINISTRATION", "Auditlog","frmAuditLog",         admin),
                new NavDefinition("errorlog",    "Error Log",         "\uE7BA", "ADMINISTRATION", "ErrorLog","frmErrorLog",         admin),
               new NavDefinition("branches", "Branches", "\uE81D", "ADMINISTRATION", "Branches", "FrmBranches", admin)
            };
        }

        private bool CanAccess(NavDefinition definition)
        {
            if (definition.Roles == null || definition.Roles.Length == 0)
            {
                return true;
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
                return; // إذا كبس No يبقى في الواجهة الرئيسية ولا يتغير شيء
            }

            _loggedOut = true;
            LoggedOut?.Invoke(this, EventArgs.Empty);
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void frmMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            // لا تظهر رسالة الخروج عند تسجيل الخروج أو الإغلاق البرمجي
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
            // ينهي التطبيق فقط إذا لم يكن السبب تسجيل خروج
            if (!_loggedOut)
            {
                Application.Exit();
            }
        }

        /* ============================ NAVIGATION ============================ */

        private void BuildNavigation()
        {
            flowNav.SuspendLayout();
            flowNav.Controls.Clear();
            _navItems.Clear();

            string lastSection = null;
            List<NavItemControl> sectionItems = null;

            foreach (NavDefinition definition in _definitions)
            {
                if (!CanAccess(definition))
                {
                    continue;
                }

                // A section header is created only when the user can see at least one item in it
                if (definition.Section != lastSection)
                {
                    lastSection = definition.Section;
                    sectionItems = new List<NavItemControl>();

                    if (definition.Section.Length > 0)
                    {
                        flowNav.Controls.Add(CreateSectionHeader(definition.Section, sectionItems));
                    }
                }

                NavItemControl item = new NavItemControl(definition.Key, definition.Title, definition.Glyph, _hasIconFont);
                item.Width = pnlSidebar.Width;
                item.Click += NavItem_Click;

                sectionItems.Add(item);
                _navItems.Add(item);
                flowNav.Controls.Add(item);
            }

            flowNav.ResumeLayout();
        }

        // Clicking a section header collapses / expands its items
        private Control CreateSectionHeader(string text, List<NavItemControl> items)
        {
            Label header = new Label();
            header.AutoSize = false;
            header.Width = pnlSidebar.Width;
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

                foreach (NavItemControl item in items)
                {
                    item.Visible = expanded;
                }

                header.Text = text + (expanded ? "  \u25BE" : "  \u25B8");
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
                SetContent(GetDashboard());
                RefreshDashboard();
            }
            else
            {
                SetContent(CreateScreen(definition));
            }
        }// Finds a form class by name in this project (same namespace) and creates it.
        // If it does not exist yet, or fails to open, a placeholder is shown instead.
        private Control CreateScreen(NavDefinition definition)
        {
            Type screenType = typeof(frmMain).Assembly.GetType(typeof(frmMain).Namespace + "." +definition.SubFolder +"."+ definition.TypeName);

            if (screenType == null || !typeof(Control).IsAssignableFrom(screenType))
            {
                return BuildPlaceholder(definition.Title, definition.TypeName);
            }

            try
            {
                return (Control)Activator.CreateInstance(screenType);
            }
            catch (Exception ex)
            {
                Exception cause = ex.InnerException ?? ex;
                MessageBox.Show("The screen \"" + definition.Title + "\" could not be opened." + Environment.NewLine + cause.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                return BuildPlaceholder(definition.Title, definition.TypeName);
            }
        }

        // Shows a screen inside the content area (a Form is embedded, not shown as a separate window)
        private void SetContent(Control content)
        {
            Control old = _currentContent;

            pnlContent.SuspendLayout();
            pnlContent.Controls.Clear();

            // The dashboard is created once and reused, every other screen is closed and recreated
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
            }

            content.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(content);
            _currentContent = content;

            pnlContent.ResumeLayout();

            if (newForm != null)
            {
                newForm.Show();
            }
        }

        private Control BuildPlaceholder(string title, string typeName)
        {
            Label placeholder = new Label();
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

        // Call this from your BLL code to fill the four cards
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
        }// Runs every time the dashboard is shown.
        // TODO: load the numbers through your BLL, then call SetDashboardValues(...), for example:
        //   SetDashboardValues(clsSaleInvoice.GetTodayTotal(branchID), clsPurchaseInvoice.GetTodayTotal(branchID),
        //                      clsBranchInventory.GetLowStockCount(branchID), clsBranchTransfer.GetPendingCount());
        // Until then the cards show a dash.
        private void RefreshDashboard()
        {
        }

        private Panel BuildDashboard()
        {
            FlowLayoutPanel root = new FlowLayoutPanel();
            root.FlowDirection = FlowDirection.TopDown;
            root.WrapContents = false;
            root.AutoScroll = true;
            root.BackColor = UiTheme.ContentBack;
            root.Padding = new Padding(32, 28, 32, 28);

            Label welcome = new Label();
            welcome.AutoSize = true;
            welcome.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            welcome.ForeColor = UiTheme.TextDark;
            welcome.Margin = new Padding(0, 0, 0, 2);
            welcome.Text = "Welcome back, " + FirstName(CurrentUserName);

            Label subtitle = new Label();
            subtitle.AutoSize = true;
            subtitle.Font = new Font("Segoe UI", 10F);
            subtitle.ForeColor = UiTheme.TextSub;
            subtitle.Margin = new Padding(2, 0, 0, 24);
            subtitle.Text = DisplayRole(CurrentRole) + "   \u2022   " + CurrentBranchName;

            TableLayoutPanel cards = new TableLayoutPanel();
            cards.ColumnCount = 4;
            cards.RowCount = 1;
            cards.Height = 118;
            cards.Width = 900;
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
            quick.WrapContents = false;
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

            root.Resize += (s, e) =>
            {
                cards.Width = Math.Max(400, root.ClientSize.Width - root.Padding.Horizontal);
            };

            return root;
        }
        private Panel CreateKpiCard(string title, string hint, Color accent, out Label valueLabel)
        {
            Panel card = new Panel();
            card.Dock = DockStyle.Fill;
            card.BackColor = Color.White;
            card.Margin = new Padding(0, 0, 16, 0);

            card.Paint += (s, e) =>
            {
                using (Pen border = new Pen(UiTheme.Border))
                using (SolidBrush bar = new SolidBrush(accent))
                {
                    e.Graphics.DrawRectangle(border, 0, 0, card.Width - 1, card.Height - 1);
                    e.Graphics.FillRectangle(bar, 0, 0, card.Width, 4);
                }
            };

            Label lblTitle = new Label();
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 8.25F, FontStyle.Bold);
            lblTitle.ForeColor = UiTheme.TextSub;
            lblTitle.Location = new Point(18, 20);
            lblTitle.Text = title.ToUpperInvariant();

            Label lblValue = new Label();
            lblValue.AutoSize = true;
            lblValue.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblValue.ForeColor = UiTheme.TextDark;
            lblValue.Location = new Point(16, 40);
            lblValue.Text = "\u2014";

            Label lblHint = new Label();
            lblHint.AutoSize = true;
            lblHint.Font = new Font("Segoe UI", 8.5F);
            lblHint.ForeColor = UiTheme.TextSub;
            lblHint.Location = new Point(18, 86);
            lblHint.Text = hint;

            card.Controls.Add(lblTitle);
            card.Controls.Add(lblValue);
            card.Controls.Add(lblHint);

            valueLabel = lblValue;
            return card;
        }

        private void AddQuickButton(FlowLayoutPanel container, string text, string key)
        {
            // The same permission rules as the sidebar: a role never sees a shortcut it cannot use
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
            using (Pen line = new Pen(UiTheme.Border))
            {
                e.Graphics.DrawLine(line, 0, pnlHeader.Height - 1, pnlHeader.Width, pnlHeader.Height - 1);
            }
        }

        private void ConfigureLogoutButton()
        {
            if (_hasIconFont)
            {
                btnLogout.Font = new Font("Segoe MDL2 Assets", 12F);
                btnLogout.Text = "\uE7E8";
            }
            else
            {
                btnLogout.Text = "Exit";
            }
            toolTip.SetToolTip(btnLogout, "Log out");
        }

        private static bool IsFontInstalled(string fontName)
        {
            using (InstalledFontCollection fonts = new InstalledFontCollection())
            {
                return fonts.Families.Any(f => f.Name.Equals(fontName, StringComparison.OrdinalIgnoreCase));
            }
        }

        // "GeneralManager" -> "General Manager"
        private static string DisplayRole(string role)
        {
            return Regex.Replace(role ?? string.Empty, "(?<=[a-z])(?=[A-Z])", " ");
        }

        private static string FirstName(string fullName)
        {
            string[] parts = (fullName ?? string.Empty).Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            return parts.Length > 0 ? parts[0] : "User";
        }

        private static string GetInitials(string fullName)
        {
            string[] parts = (fullName ?? string.Empty).Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length == 0)
            {
                return "?";
            }

            string initials = parts[0].Substring(0, 1);

            if (parts.Length > 1)
            {
                initials += parts[parts.Length - 1].Substring(0, 1);
            }

            return initials.ToUpperInvariant();
        }

        private sealed class NavDefinition
        {
            public readonly string Key;
            public readonly string Title;
            public readonly string Glyph;
            public readonly string Section;
            public readonly string SubFolder;
            public readonly string TypeName;
            public readonly string[] Roles;

            public NavDefinition(string key, string title, string glyph, string section,string folder , string typeName, string[] roles)
            {
                Key = key;
                Title = title;
                Glyph = glyph;
                Section = section;
                SubFolder = folder;
                TypeName = typeName;
                Roles = roles;
            }
        }
    }

    // Colors used by the main window
    internal static class UiTheme
    {
        public static readonly Color SidebarBack = Color.FromArgb(17, 24, 39);
        public static readonly Color SidebarHover = Color.FromArgb(24, 33, 49);
        public static readonly Color SidebarActive = Color.FromArgb(31, 41, 55);
        public static readonly Color Accent = Color.FromArgb(59, 130, 246);
        public static readonly Color AccentLight = Color.FromArgb(96, 165, 250);
        public static readonly Color TextMuted = Color.FromArgb(156, 163, 175);
        public static readonly Color TextSection = Color.FromArgb(107, 114, 128);
        public static readonly Color ContentBack = Color.FromArgb(243, 244, 246);
        public static readonly Color Border = Color.FromArgb(229, 231, 235);
        public static readonly Color TextDark = Color.FromArgb(17, 24, 39);
        public static readonly Color TextSub = Color.FromArgb(107, 114, 128);
    }

    // One row of the sidebar: accent bar + icon + text, with hover and selected states
    internal sealed class NavItemControl : Panel
    {
        private readonly Panel _accent = new Panel();
        private readonly Label _icon = new Label();
        private readonly Label _text = new Label();
        private bool _selected;
        private bool _hover;

        public string Key { get; private set; }

        public NavItemControl(string key, string text, string glyph, bool useIconFont)
        {
            Key = key;
            Height = 40;
            Margin = new Padding(0);
            Cursor = Cursors.Hand;

            _text.Text = text;
            _text.Dock = DockStyle.Fill;
            _text.TextAlign = ContentAlignment.MiddleLeft;
            _text.Font = new Font("Segoe UI", 10F);
            _text.BackColor = Color.Transparent;

            _icon.Dock = DockStyle.Left;
            _icon.TextAlign = ContentAlignment.MiddleCenter;
            _icon.BackColor = Color.Transparent; if (useIconFont)
            {
                _icon.Width = 52;
                _icon.Font = new Font("Segoe MDL2 Assets", 12F);
                _icon.Text = glyph;
            }
            else
            {
                _icon.Width = 16;
            }

            _accent.Dock = DockStyle.Left;
            _accent.Width = 4;

            // Fill first, then the left-docked controls (the later one is docked first = leftmost)
            Controls.Add(_text);
            Controls.Add(_icon);
            Controls.Add(_accent);

            foreach (Control c in new Control[] { this, _accent, _icon, _text })
            {
                c.MouseEnter += HoverChanged;
                c.MouseLeave += HoverChanged;
            }

            _accent.Click += (s, e) => OnClick(e);
            _icon.Click += (s, e) => OnClick(e);
            _text.Click += (s, e) => OnClick(e);

            UpdateVisual();
        }

        public bool Selected
        {
            get { return _selected; }
            set
            {
                _selected = value;
                UpdateVisual();
            }
        }

        private void HoverChanged(object sender, EventArgs e)
        {
            _hover = ClientRectangle.Contains(PointToClient(Cursor.Position));
            UpdateVisual();
        }

        private void UpdateVisual()
        {
            Color back = _selected ? UiTheme.SidebarActive : (_hover ? UiTheme.SidebarHover : UiTheme.SidebarBack);

            BackColor = back;
            _accent.BackColor = _selected ? UiTheme.Accent : back;
            _icon.ForeColor = _selected ? UiTheme.AccentLight : UiTheme.TextMuted;
            _text.ForeColor = (_selected || _hover) ? Color.White : UiTheme.TextMuted;
        }
    }
}