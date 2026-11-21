using BaseLogic;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Q1_WarrantSystem
{
    public partial class FormWarrantTrialLog : Form
    {
        private string MasterTableName = "Warrant_Master";
        private string TrialLogTableName = "Warrant_Trial_Log";
        private string MasterQuerySql;
        private string TrialLogQuerySql;
        private DataGridViewRow currentRow = null;

        public FormWarrantTrialLog()
        {
            InitializeComponent();
            MasterQuerySql = $"select * from {MasterTableName} WHERE {{0}}";
            TrialLogQuerySql = $"select top 10 * from {TrialLogTableName} WHERE {{0}} order by Created_Time desc";

            GridFuncs.SetGridTitles(grdWarrantMaster, MasterTableName);
            GridFuncs.SetGridTitles(grdTrialLog, TrialLogTableName);

            LoadMasterData(string.Format(MasterQuerySql, "1=1"));
            LoadTrialLogData(string.Format(TrialLogQuerySql, "1=1"));

            btnQuery.Click += BtnQuery_Click;
            btnSaveTrial.Click += BtnSaveTrial_Click;

            grdWarrantMaster.CurrentCellChanged += GrdWarrantMaster_CurrentCellChanged;
        }

        private void GrdWarrantMaster_CurrentCellChanged(object sender, EventArgs e)
        {
            if (grdWarrantMaster.CurrentRow == currentRow) return;

            currentRow = grdWarrantMaster.CurrentRow;

            DataRowView rowView = currentRow?.DataBoundItem as DataRowView;
            if (rowView == null) return;

            string warrantId = rowView["Warrant_ID"].ToString();
            LoadTrialLogData(string.Format(TrialLogQuerySql, $"Warrant_ID = '{warrantId}'"));
        }

        private void BtnQuery_Click(object sender, EventArgs e)
        {
            LoadMasterData(string.Format(MasterQuerySql, $"Warrant_ID like '%{tbQueryWarrantID.Text}%'"));
            LoadTrialLogData(string.Format(TrialLogQuerySql, "1=0"));
        }

        private void LoadMasterData(string sql)
        {
            dsQ1.Warrant_Master.Clear();
            DataTable dt = SqlFuncs.GetQueryTable(sql);
            dsQ1.Warrant_Master.Merge(dt);
            grdWarrantMaster.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
        }

        private void LoadTrialLogData(string sql)
        {
            dsQ1.Warrant_Trial_Log.Clear();
            DataTable dt = SqlFuncs.GetQueryTable(sql);
            dsQ1.Warrant_Trial_Log.Merge(dt);
        }

        private void BtnSaveTrial_Click(object sender, EventArgs e)
        {
            SqlFuncs.DoExecSql($@"INSERT {TrialLogTableName}
SELECT '{tbWarrantID.Text}', {numMarketPrice.Value}, {numTheoryPrice.Value}, {numHedgeQty.Value}, getdate()");

            LoadTrialLogData(string.Format(TrialLogQuerySql, $"Warrant_ID like '%{tbQueryWarrantID.Text}%'"));
        }
    }
}