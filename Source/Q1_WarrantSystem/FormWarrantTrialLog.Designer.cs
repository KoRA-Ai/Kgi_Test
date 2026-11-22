
namespace Q1_WarrantSystem
{
    partial class FormWarrantTrialLog
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.pnlMaster = new System.Windows.Forms.Panel();
            this.splitContainer2 = new System.Windows.Forms.SplitContainer();
            this.btnQuery = new System.Windows.Forms.Button();
            this.lbQueryWarrantID = new System.Windows.Forms.Label();
            this.tbQueryWarrantID = new System.Windows.Forms.TextBox();
            this.grdWarrantMaster = new System.Windows.Forms.DataGridView();
            this.warrantIDDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.strikePriceDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.conversionRatioDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.warrantTypeDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.positionQtyDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dsQ1BindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.dsQ1 = new Q1_WarrantSystem.DsQ1();
            this.pnlTrial = new System.Windows.Forms.Panel();
            this.splitContainer3 = new System.Windows.Forms.SplitContainer();
            this.lbWarrantID = new System.Windows.Forms.Label();
            this.lbHedgeQty = new System.Windows.Forms.Label();
            this.tbWarrantID = new System.Windows.Forms.TextBox();
            this.numHedgeQty = new System.Windows.Forms.NumericUpDown();
            this.numMarketPrice = new System.Windows.Forms.NumericUpDown();
            this.lbTheoryPrice = new System.Windows.Forms.Label();
            this.btnSaveTrial = new System.Windows.Forms.Button();
            this.numTheoryPrice = new System.Windows.Forms.NumericUpDown();
            this.lbMarketPrice = new System.Windows.Forms.Label();
            this.grdTrialLog = new System.Windows.Forms.DataGridView();
            this.logIDDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.warrantIDDataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.marketPriceDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.theoryPriceDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.hedgeQtyDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.createdTimeDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.pnlMaster.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).BeginInit();
            this.splitContainer2.Panel1.SuspendLayout();
            this.splitContainer2.Panel2.SuspendLayout();
            this.splitContainer2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grdWarrantMaster)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dsQ1BindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dsQ1)).BeginInit();
            this.pnlTrial.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer3)).BeginInit();
            this.splitContainer3.Panel1.SuspendLayout();
            this.splitContainer3.Panel2.SuspendLayout();
            this.splitContainer3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numHedgeQty)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMarketPrice)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTheoryPrice)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grdTrialLog)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlMaster
            // 
            this.pnlMaster.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlMaster.Controls.Add(this.splitContainer2);
            this.pnlMaster.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMaster.Location = new System.Drawing.Point(0, 0);
            this.pnlMaster.Name = "pnlMaster";
            this.pnlMaster.Size = new System.Drawing.Size(543, 940);
            this.pnlMaster.TabIndex = 0;
            // 
            // splitContainer2
            // 
            this.splitContainer2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer2.Location = new System.Drawing.Point(0, 0);
            this.splitContainer2.Name = "splitContainer2";
            this.splitContainer2.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer2.Panel1
            // 
            this.splitContainer2.Panel1.Controls.Add(this.btnQuery);
            this.splitContainer2.Panel1.Controls.Add(this.lbQueryWarrantID);
            this.splitContainer2.Panel1.Controls.Add(this.tbQueryWarrantID);
            // 
            // splitContainer2.Panel2
            // 
            this.splitContainer2.Panel2.Controls.Add(this.grdWarrantMaster);
            this.splitContainer2.Size = new System.Drawing.Size(541, 938);
            this.splitContainer2.SplitterDistance = 118;
            this.splitContainer2.TabIndex = 4;
            // 
            // btnQuery
            // 
            this.btnQuery.Font = new System.Drawing.Font("PMingLiU", 10F);
            this.btnQuery.Location = new System.Drawing.Point(346, 58);
            this.btnQuery.Name = "btnQuery";
            this.btnQuery.Size = new System.Drawing.Size(154, 38);
            this.btnQuery.TabIndex = 2;
            this.btnQuery.Text = "查詢";
            this.btnQuery.UseVisualStyleBackColor = true;
            // 
            // lbQueryWarrantID
            // 
            this.lbQueryWarrantID.Font = new System.Drawing.Font("PMingLiU", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.lbQueryWarrantID.Location = new System.Drawing.Point(64, 64);
            this.lbQueryWarrantID.Name = "lbQueryWarrantID";
            this.lbQueryWarrantID.Size = new System.Drawing.Size(100, 22);
            this.lbQueryWarrantID.TabIndex = 0;
            this.lbQueryWarrantID.Text = "權證代碼";
            this.lbQueryWarrantID.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // tbQueryWarrantID
            // 
            this.tbQueryWarrantID.Location = new System.Drawing.Point(171, 60);
            this.tbQueryWarrantID.MaxLength = 10;
            this.tbQueryWarrantID.Name = "tbQueryWarrantID";
            this.tbQueryWarrantID.Size = new System.Drawing.Size(169, 29);
            this.tbQueryWarrantID.TabIndex = 1;
            // 
            // grdWarrantMaster
            // 
            this.grdWarrantMaster.AutoGenerateColumns = false;
            this.grdWarrantMaster.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.grdWarrantMaster.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.warrantIDDataGridViewTextBoxColumn,
            this.strikePriceDataGridViewTextBoxColumn,
            this.conversionRatioDataGridViewTextBoxColumn,
            this.warrantTypeDataGridViewTextBoxColumn,
            this.positionQtyDataGridViewTextBoxColumn});
            this.grdWarrantMaster.DataMember = "Warrant_Master";
            this.grdWarrantMaster.DataSource = this.dsQ1BindingSource;
            this.grdWarrantMaster.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grdWarrantMaster.Location = new System.Drawing.Point(0, 0);
            this.grdWarrantMaster.Name = "grdWarrantMaster";
            this.grdWarrantMaster.ReadOnly = true;
            this.grdWarrantMaster.RowHeadersWidth = 62;
            this.grdWarrantMaster.RowTemplate.Height = 31;
            this.grdWarrantMaster.Size = new System.Drawing.Size(541, 816);
            this.grdWarrantMaster.TabIndex = 3;
            // 
            // warrantIDDataGridViewTextBoxColumn
            // 
            this.warrantIDDataGridViewTextBoxColumn.DataPropertyName = "Warrant_ID";
            this.warrantIDDataGridViewTextBoxColumn.HeaderText = "Warrant_ID";
            this.warrantIDDataGridViewTextBoxColumn.MinimumWidth = 8;
            this.warrantIDDataGridViewTextBoxColumn.Name = "warrantIDDataGridViewTextBoxColumn";
            this.warrantIDDataGridViewTextBoxColumn.ReadOnly = true;
            this.warrantIDDataGridViewTextBoxColumn.Width = 150;
            // 
            // strikePriceDataGridViewTextBoxColumn
            // 
            this.strikePriceDataGridViewTextBoxColumn.DataPropertyName = "Strike_Price";
            this.strikePriceDataGridViewTextBoxColumn.HeaderText = "Strike_Price";
            this.strikePriceDataGridViewTextBoxColumn.MinimumWidth = 8;
            this.strikePriceDataGridViewTextBoxColumn.Name = "strikePriceDataGridViewTextBoxColumn";
            this.strikePriceDataGridViewTextBoxColumn.ReadOnly = true;
            this.strikePriceDataGridViewTextBoxColumn.Width = 150;
            // 
            // conversionRatioDataGridViewTextBoxColumn
            // 
            this.conversionRatioDataGridViewTextBoxColumn.DataPropertyName = "Conversion_Ratio";
            this.conversionRatioDataGridViewTextBoxColumn.HeaderText = "Conversion_Ratio";
            this.conversionRatioDataGridViewTextBoxColumn.MinimumWidth = 8;
            this.conversionRatioDataGridViewTextBoxColumn.Name = "conversionRatioDataGridViewTextBoxColumn";
            this.conversionRatioDataGridViewTextBoxColumn.ReadOnly = true;
            this.conversionRatioDataGridViewTextBoxColumn.Width = 150;
            // 
            // warrantTypeDataGridViewTextBoxColumn
            // 
            this.warrantTypeDataGridViewTextBoxColumn.DataPropertyName = "Warrant_Type";
            this.warrantTypeDataGridViewTextBoxColumn.HeaderText = "Warrant_Type";
            this.warrantTypeDataGridViewTextBoxColumn.MinimumWidth = 8;
            this.warrantTypeDataGridViewTextBoxColumn.Name = "warrantTypeDataGridViewTextBoxColumn";
            this.warrantTypeDataGridViewTextBoxColumn.ReadOnly = true;
            this.warrantTypeDataGridViewTextBoxColumn.Width = 150;
            // 
            // positionQtyDataGridViewTextBoxColumn
            // 
            this.positionQtyDataGridViewTextBoxColumn.DataPropertyName = "Position_Qty";
            this.positionQtyDataGridViewTextBoxColumn.HeaderText = "Position_Qty";
            this.positionQtyDataGridViewTextBoxColumn.MinimumWidth = 8;
            this.positionQtyDataGridViewTextBoxColumn.Name = "positionQtyDataGridViewTextBoxColumn";
            this.positionQtyDataGridViewTextBoxColumn.ReadOnly = true;
            this.positionQtyDataGridViewTextBoxColumn.Width = 150;
            // 
            // dsQ1BindingSource
            // 
            this.dsQ1BindingSource.DataSource = this.dsQ1;
            this.dsQ1BindingSource.Position = 0;
            // 
            // dsQ1
            // 
            this.dsQ1.DataSetName = "DsQ1";
            this.dsQ1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // pnlTrial
            // 
            this.pnlTrial.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlTrial.Controls.Add(this.splitContainer3);
            this.pnlTrial.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTrial.Location = new System.Drawing.Point(0, 0);
            this.pnlTrial.Name = "pnlTrial";
            this.pnlTrial.Size = new System.Drawing.Size(1357, 940);
            this.pnlTrial.TabIndex = 1;
            // 
            // splitContainer3
            // 
            this.splitContainer3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer3.Location = new System.Drawing.Point(0, 0);
            this.splitContainer3.Name = "splitContainer3";
            this.splitContainer3.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer3.Panel1
            // 
            this.splitContainer3.Panel1.Controls.Add(this.lbWarrantID);
            this.splitContainer3.Panel1.Controls.Add(this.lbHedgeQty);
            this.splitContainer3.Panel1.Controls.Add(this.tbWarrantID);
            this.splitContainer3.Panel1.Controls.Add(this.numHedgeQty);
            this.splitContainer3.Panel1.Controls.Add(this.numMarketPrice);
            this.splitContainer3.Panel1.Controls.Add(this.lbTheoryPrice);
            this.splitContainer3.Panel1.Controls.Add(this.btnSaveTrial);
            this.splitContainer3.Panel1.Controls.Add(this.numTheoryPrice);
            this.splitContainer3.Panel1.Controls.Add(this.lbMarketPrice);
            // 
            // splitContainer3.Panel2
            // 
            this.splitContainer3.Panel2.Controls.Add(this.grdTrialLog);
            this.splitContainer3.Size = new System.Drawing.Size(1355, 938);
            this.splitContainer3.SplitterDistance = 208;
            this.splitContainer3.TabIndex = 13;
            // 
            // lbWarrantID
            // 
            this.lbWarrantID.Font = new System.Drawing.Font("PMingLiU", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.lbWarrantID.Location = new System.Drawing.Point(21, 58);
            this.lbWarrantID.Name = "lbWarrantID";
            this.lbWarrantID.Size = new System.Drawing.Size(100, 22);
            this.lbWarrantID.TabIndex = 3;
            this.lbWarrantID.Text = "權證代碼";
            this.lbWarrantID.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lbHedgeQty
            // 
            this.lbHedgeQty.Font = new System.Drawing.Font("PMingLiU", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.lbHedgeQty.Location = new System.Drawing.Point(303, 166);
            this.lbHedgeQty.Name = "lbHedgeQty";
            this.lbHedgeQty.Size = new System.Drawing.Size(153, 22);
            this.lbHedgeQty.TabIndex = 11;
            this.lbHedgeQty.Text = "建議避險張數";
            this.lbHedgeQty.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // tbWarrantID
            // 
            this.tbWarrantID.Location = new System.Drawing.Point(128, 54);
            this.tbWarrantID.Name = "tbWarrantID";
            this.tbWarrantID.ReadOnly = true;
            this.tbWarrantID.Size = new System.Drawing.Size(169, 29);
            this.tbWarrantID.TabIndex = 4;
            // 
            // numHedgeQty
            // 
            this.numHedgeQty.DecimalPlaces = 2;
            this.numHedgeQty.Location = new System.Drawing.Point(462, 164);
            this.numHedgeQty.Name = "numHedgeQty";
            this.numHedgeQty.Size = new System.Drawing.Size(170, 29);
            this.numHedgeQty.TabIndex = 10;
            // 
            // numMarketPrice
            // 
            this.numMarketPrice.DecimalPlaces = 4;
            this.numMarketPrice.Location = new System.Drawing.Point(128, 114);
            this.numMarketPrice.Name = "numMarketPrice";
            this.numMarketPrice.Size = new System.Drawing.Size(170, 29);
            this.numMarketPrice.TabIndex = 5;
            // 
            // lbTheoryPrice
            // 
            this.lbTheoryPrice.Font = new System.Drawing.Font("PMingLiU", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.lbTheoryPrice.Location = new System.Drawing.Point(21, 166);
            this.lbTheoryPrice.Name = "lbTheoryPrice";
            this.lbTheoryPrice.Size = new System.Drawing.Size(100, 22);
            this.lbTheoryPrice.TabIndex = 9;
            this.lbTheoryPrice.Text = "理論價值";
            this.lbTheoryPrice.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // btnSaveTrial
            // 
            this.btnSaveTrial.Font = new System.Drawing.Font("PMingLiU", 10F);
            this.btnSaveTrial.Location = new System.Drawing.Point(648, 162);
            this.btnSaveTrial.Name = "btnSaveTrial";
            this.btnSaveTrial.Size = new System.Drawing.Size(200, 38);
            this.btnSaveTrial.TabIndex = 6;
            this.btnSaveTrial.Text = "儲存試算結果";
            this.btnSaveTrial.UseVisualStyleBackColor = true;
            // 
            // numTheoryPrice
            // 
            this.numTheoryPrice.DecimalPlaces = 4;
            this.numTheoryPrice.Location = new System.Drawing.Point(128, 164);
            this.numTheoryPrice.Name = "numTheoryPrice";
            this.numTheoryPrice.Size = new System.Drawing.Size(170, 29);
            this.numTheoryPrice.TabIndex = 8;
            // 
            // lbMarketPrice
            // 
            this.lbMarketPrice.Font = new System.Drawing.Font("PMingLiU", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.lbMarketPrice.Location = new System.Drawing.Point(21, 117);
            this.lbMarketPrice.Name = "lbMarketPrice";
            this.lbMarketPrice.Size = new System.Drawing.Size(100, 22);
            this.lbMarketPrice.TabIndex = 7;
            this.lbMarketPrice.Text = "標的股價";
            this.lbMarketPrice.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // grdTrialLog
            // 
            this.grdTrialLog.AutoGenerateColumns = false;
            this.grdTrialLog.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.grdTrialLog.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.logIDDataGridViewTextBoxColumn,
            this.warrantIDDataGridViewTextBoxColumn1,
            this.marketPriceDataGridViewTextBoxColumn,
            this.theoryPriceDataGridViewTextBoxColumn,
            this.hedgeQtyDataGridViewTextBoxColumn,
            this.createdTimeDataGridViewTextBoxColumn});
            this.grdTrialLog.DataMember = "Warrant_Trial_Log";
            this.grdTrialLog.DataSource = this.dsQ1BindingSource;
            this.grdTrialLog.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grdTrialLog.Location = new System.Drawing.Point(0, 0);
            this.grdTrialLog.Name = "grdTrialLog";
            this.grdTrialLog.ReadOnly = true;
            this.grdTrialLog.RowHeadersWidth = 62;
            this.grdTrialLog.RowTemplate.Height = 31;
            this.grdTrialLog.Size = new System.Drawing.Size(1355, 726);
            this.grdTrialLog.TabIndex = 12;
            // 
            // logIDDataGridViewTextBoxColumn
            // 
            this.logIDDataGridViewTextBoxColumn.DataPropertyName = "Log_ID";
            this.logIDDataGridViewTextBoxColumn.HeaderText = "Log_ID";
            this.logIDDataGridViewTextBoxColumn.MinimumWidth = 8;
            this.logIDDataGridViewTextBoxColumn.Name = "logIDDataGridViewTextBoxColumn";
            this.logIDDataGridViewTextBoxColumn.ReadOnly = true;
            this.logIDDataGridViewTextBoxColumn.Width = 150;
            // 
            // warrantIDDataGridViewTextBoxColumn1
            // 
            this.warrantIDDataGridViewTextBoxColumn1.DataPropertyName = "Warrant_ID";
            this.warrantIDDataGridViewTextBoxColumn1.HeaderText = "Warrant_ID";
            this.warrantIDDataGridViewTextBoxColumn1.MinimumWidth = 8;
            this.warrantIDDataGridViewTextBoxColumn1.Name = "warrantIDDataGridViewTextBoxColumn1";
            this.warrantIDDataGridViewTextBoxColumn1.ReadOnly = true;
            this.warrantIDDataGridViewTextBoxColumn1.Width = 150;
            // 
            // marketPriceDataGridViewTextBoxColumn
            // 
            this.marketPriceDataGridViewTextBoxColumn.DataPropertyName = "Market_Price";
            this.marketPriceDataGridViewTextBoxColumn.HeaderText = "Market_Price";
            this.marketPriceDataGridViewTextBoxColumn.MinimumWidth = 8;
            this.marketPriceDataGridViewTextBoxColumn.Name = "marketPriceDataGridViewTextBoxColumn";
            this.marketPriceDataGridViewTextBoxColumn.ReadOnly = true;
            this.marketPriceDataGridViewTextBoxColumn.Width = 150;
            // 
            // theoryPriceDataGridViewTextBoxColumn
            // 
            this.theoryPriceDataGridViewTextBoxColumn.DataPropertyName = "Theory_Price";
            this.theoryPriceDataGridViewTextBoxColumn.HeaderText = "Theory_Price";
            this.theoryPriceDataGridViewTextBoxColumn.MinimumWidth = 8;
            this.theoryPriceDataGridViewTextBoxColumn.Name = "theoryPriceDataGridViewTextBoxColumn";
            this.theoryPriceDataGridViewTextBoxColumn.ReadOnly = true;
            this.theoryPriceDataGridViewTextBoxColumn.Width = 150;
            // 
            // hedgeQtyDataGridViewTextBoxColumn
            // 
            this.hedgeQtyDataGridViewTextBoxColumn.DataPropertyName = "Hedge_Qty";
            this.hedgeQtyDataGridViewTextBoxColumn.HeaderText = "Hedge_Qty";
            this.hedgeQtyDataGridViewTextBoxColumn.MinimumWidth = 8;
            this.hedgeQtyDataGridViewTextBoxColumn.Name = "hedgeQtyDataGridViewTextBoxColumn";
            this.hedgeQtyDataGridViewTextBoxColumn.ReadOnly = true;
            this.hedgeQtyDataGridViewTextBoxColumn.Width = 150;
            // 
            // createdTimeDataGridViewTextBoxColumn
            // 
            this.createdTimeDataGridViewTextBoxColumn.DataPropertyName = "Created_Time";
            this.createdTimeDataGridViewTextBoxColumn.HeaderText = "Created_Time";
            this.createdTimeDataGridViewTextBoxColumn.MinimumWidth = 8;
            this.createdTimeDataGridViewTextBoxColumn.Name = "createdTimeDataGridViewTextBoxColumn";
            this.createdTimeDataGridViewTextBoxColumn.ReadOnly = true;
            this.createdTimeDataGridViewTextBoxColumn.Width = 150;
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.pnlMaster);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.pnlTrial);
            this.splitContainer1.Size = new System.Drawing.Size(1904, 940);
            this.splitContainer1.SplitterDistance = 543;
            this.splitContainer1.TabIndex = 2;
            // 
            // FormWarrantTrialLog
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1904, 940);
            this.Controls.Add(this.splitContainer1);
            this.Name = "FormWarrantTrialLog";
            this.Text = "FormWarrantTrialLog";
            this.pnlMaster.ResumeLayout(false);
            this.splitContainer2.Panel1.ResumeLayout(false);
            this.splitContainer2.Panel1.PerformLayout();
            this.splitContainer2.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).EndInit();
            this.splitContainer2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grdWarrantMaster)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dsQ1BindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dsQ1)).EndInit();
            this.pnlTrial.ResumeLayout(false);
            this.splitContainer3.Panel1.ResumeLayout(false);
            this.splitContainer3.Panel1.PerformLayout();
            this.splitContainer3.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer3)).EndInit();
            this.splitContainer3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.numHedgeQty)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMarketPrice)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTheoryPrice)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grdTrialLog)).EndInit();
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlMaster;
        private System.Windows.Forms.DataGridView grdWarrantMaster;
        private System.Windows.Forms.Button btnQuery;
        private System.Windows.Forms.TextBox tbQueryWarrantID;
        private System.Windows.Forms.Label lbQueryWarrantID;
        private System.Windows.Forms.Panel pnlTrial;
        private System.Windows.Forms.DataGridView grdTrialLog;
        private System.Windows.Forms.Label lbHedgeQty;
        private System.Windows.Forms.NumericUpDown numHedgeQty;
        private System.Windows.Forms.Label lbTheoryPrice;
        private System.Windows.Forms.NumericUpDown numTheoryPrice;
        private System.Windows.Forms.Label lbMarketPrice;
        private System.Windows.Forms.Button btnSaveTrial;
        private System.Windows.Forms.NumericUpDown numMarketPrice;
        private System.Windows.Forms.TextBox tbWarrantID;
        private System.Windows.Forms.Label lbWarrantID;
        private DsQ1 dsQ1;
        private System.Windows.Forms.DataGridViewTextBoxColumn warrantIDDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn strikePriceDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn conversionRatioDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn warrantTypeDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn positionQtyDataGridViewTextBoxColumn;
        private System.Windows.Forms.BindingSource dsQ1BindingSource;
        private System.Windows.Forms.DataGridViewTextBoxColumn logIDDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn warrantIDDataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn marketPriceDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn theoryPriceDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn hedgeQtyDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn createdTimeDataGridViewTextBoxColumn;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.SplitContainer splitContainer2;
        private System.Windows.Forms.SplitContainer splitContainer3;
    }
}