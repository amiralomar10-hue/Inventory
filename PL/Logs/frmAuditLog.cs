using System;
using System.Data;
using System.Text;
using System.Windows.Forms;
using BLL;
using BLL.Models;

namespace PL.Logs
{
    public partial class frmAuditLog : Form
    {
        public frmAuditLog()
        {
            InitializeComponent();
            Load += frmAuditLog_Load;
            bRefresh.Click += (s, e) => LoadData();
            bClose.Click += (s, e) => Close();
            dgvAuditLog.DoubleClick += (s, e) => ShowDetails();
            tsmShowDetails.Click += (s, e) => ShowDetails();
        }

        private void frmAuditLog_Load(object sender, EventArgs e)
        {
            try
            {
                clsPermissionGuard.EnsurePermission(PermissionCodes.LogsView);
                dtpTo.Value = DateTime.Today;
                dtpFrom.Value = DateTime.Today.AddDays(-7);
                LoadData();
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(ex.Message, "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                BeginInvoke(new Action(Close));
            }
        }

        private void LoadData()
        {
            DateTime fromDate = dtpFrom.Value.Date;
            DateTime toDate = dtpTo.Value.Date.AddDays(1).AddSeconds(-1);
            if (fromDate > toDate)
            {
                MessageBox.Show("From date cannot be later than To date.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // عدّل اسم الكلاس/الدالة حسب الـ BLL لديك
            DataTable dt = clsAuditLog.GetAuditLogs(null, fromDate, toDate) ?? new DataTable();
            dgvAuditLog.DataSource = dt;
            tlbCount.Text = dt.Rows.Count.ToString();
        }

        private void ShowDetails()
        {
            if (dgvAuditLog.CurrentRow == null) return;
            var sb = new StringBuilder();
            foreach (DataGridViewCell cell in dgvAuditLog.CurrentRow.Cells)
                sb.AppendLine($"{dgvAuditLog.Columns[cell.ColumnIndex].HeaderText} : {cell.Value ?? "-"}");
            MessageBox.Show(sb.ToString(), "Audit Log Details", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}