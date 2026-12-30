using System;
using System.Data;
using System.Text;
using System.Windows.Forms;
using BLL;
using BLL.Models;

namespace PL.Logs
{
    public partial class frmErrorLog : Form
    {
        public frmErrorLog()
        {
            InitializeComponent();
            Load += frmErrorLog_Load;
            bRefresh.Click += (s, e) => LoadData();
            bClose.Click += (s, e) => Close();
            dgvErrorLog.DoubleClick += (s, e) => ShowDetails();
            tsmShowDetails.Click += (s, e) => ShowDetails();
        }

        private void frmErrorLog_Load(object sender, EventArgs e)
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
            DataTable dt = clsErrorLog.GetErrorLogs(fromDate, toDate) ?? new DataTable();
            dgvErrorLog.DataSource = dt;
            tlbCount.Text = dt.Rows.Count.ToString();
        }

        private void ShowDetails()
        {
            if (dgvErrorLog.CurrentRow == null) return;
            var sb = new StringBuilder();
            foreach (DataGridViewCell cell in dgvErrorLog.CurrentRow.Cells)
                sb.AppendLine($"{dgvErrorLog.Columns[cell.ColumnIndex].HeaderText} : {cell.Value ?? "-"}");
            MessageBox.Show(sb.ToString(), "Error Log Details", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}