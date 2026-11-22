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
        private DataGridViewRow currentMasterRow;
        private WarrantMaster currentMaster;

        public FormWarrantTrialLog()
        {
            InitializeComponent();
            numMarketPrice.Maximum = decimal.MaxValue;
            numHedgeQty.Maximum = decimal.MaxValue;
            numTheoryPrice.Maximum = decimal.MaxValue;

            MasterQuerySql = $"select * from {MasterTableName} WHERE {{0}}";
            TrialLogQuerySql = $"select top 10 * from {TrialLogTableName} WHERE {{0}} order by Created_Time desc";

            GridFuncs.SetGridTitles(grdWarrantMaster, MasterTableName);
            GridFuncs.SetGridTitles(grdTrialLog, TrialLogTableName);

            LoadMasterData(string.Format(MasterQuerySql, "1=1"));
            LoadTrialLogData(string.Format(TrialLogQuerySql, "1=1"));

            btnQuery.Click += BtnQuery_Click;
            btnSaveTrial.Click += BtnSaveTrial_Click;

            numMarketPrice.ValueChanged += NumMarketPrice_ValueChanged;

            grdWarrantMaster.CurrentCellChanged += GrdWarrantMaster_CurrentCellChanged;
        }

        private void NumMarketPrice_ValueChanged(object sender, EventArgs e)
        {
            decimal marketPrice = numMarketPrice.Value;

            numTheoryPrice.Value = CalcFuncs.CalcTheoryPrice(marketPrice, currentMaster);

            numHedgeQty.Value = CalcFuncs.CalcHedgeQty(marketPrice, currentMaster);
        }

        private void GrdWarrantMaster_CurrentCellChanged(object sender, EventArgs e)
        {
            if (grdWarrantMaster.CurrentRow == currentMasterRow) return;

            SetDefaultValue();

            currentMasterRow = grdWarrantMaster.CurrentRow;

            DataRowView rowView = currentMasterRow?.DataBoundItem as DataRowView;
            if (rowView == null)
            {
                btnSaveTrial.Enabled = false;
                return;
            }
            btnSaveTrial.Enabled = true;

            currentMaster = new WarrantMaster(rowView["Warrant_ID"].ToString(), Convert.ToDecimal(rowView["Strike_Price"]), Convert.ToDecimal(rowView["Conversion_Ratio"]), rowView["Warrant_Type"].ToString(), Convert.ToInt32(rowView["Position_Qty"]));
            tbWarrantID.Text = currentMaster.WarrantID;
            LoadTrialLogData(string.Format(TrialLogQuerySql, $"Warrant_ID = '{currentMaster.WarrantID}'"));
        }

        private void SetDefaultValue()
        {
            numMarketPrice.Value = 0;
            numHedgeQty.Value = 0;
            numTheoryPrice.Value = 0;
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
            if (numMarketPrice.Value <= 0 || numMarketPrice.Text == string.Empty)
            {
                MessageBox.Show("標的股價需大於0");
                return;
            }
            try
            {
                SqlFuncs.DoExecSql($@"INSERT {TrialLogTableName}
SELECT '{tbWarrantID.Text}', {numMarketPrice.Value}, {numTheoryPrice.Value}, {numHedgeQty.Value}, getdate()");
                LoadTrialLogData(string.Format(TrialLogQuerySql, $"Warrant_ID = '{currentMaster.WarrantID}'"));
                MessageBox.Show("儲存成功");
            }
            catch
            {
                throw;
            }
        }
    }

    public struct WarrantMaster
    {
        public string WarrantID;
        public decimal StrikePrice;
        public decimal ConversionRatio;
        public string WarrantType;
        public int PositionQty;

        public WarrantMaster(string warrantId, decimal strikePrice, decimal conversionRatio,
                      string warrantType, int positionQty)
        {
            WarrantID = warrantId;
            StrikePrice = strikePrice;
            ConversionRatio = conversionRatio;
            WarrantType = warrantType;
            PositionQty = positionQty;
        }
    }
}