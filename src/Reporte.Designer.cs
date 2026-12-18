namespace Fact_System
{
    partial class Reporte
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

        #region Windows Form Designer generated code




        private void InitializeComponent()
        {
            this.crystalReportViewer1 = new CrystalDecisions.Windows.Forms.CrystalReportViewer();
            this.dgvfact = new System.Windows.Forms.DataGridView();
            this.dgvmem = new System.Windows.Forms.DataGridView();
            this.dgvclient = new System.Windows.Forms.DataGridView();
            this.dgvauto = new System.Windows.Forms.DataGridView();
            this.textBox1 = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvfact)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvmem)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvclient)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvauto)).BeginInit();
            this.SuspendLayout();



            this.crystalReportViewer1.ActiveViewIndex = -1;
            this.crystalReportViewer1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.crystalReportViewer1.DisplayGroupTree = false;
            this.crystalReportViewer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.crystalReportViewer1.Location = new System.Drawing.Point(0, 0);
            this.crystalReportViewer1.Name = "crystalReportViewer1";
            this.crystalReportViewer1.SelectionFormula = "";
            this.crystalReportViewer1.ShowGroupTreeButton = false;
            this.crystalReportViewer1.Size = new System.Drawing.Size(361, 568);
            this.crystalReportViewer1.TabIndex = 0;
            this.crystalReportViewer1.ViewTimeSelectionFormula = "";



            this.dgvfact.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvfact.Location = new System.Drawing.Point(12, 182);
            this.dgvfact.Name = "dgvfact";
            this.dgvfact.Size = new System.Drawing.Size(348, 84);
            this.dgvfact.TabIndex = 1;



            this.dgvmem.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvmem.Location = new System.Drawing.Point(12, 354);
            this.dgvmem.Name = "dgvmem";
            this.dgvmem.Size = new System.Drawing.Size(348, 72);
            this.dgvmem.TabIndex = 2;



            this.dgvclient.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvclient.Location = new System.Drawing.Point(12, 432);
            this.dgvclient.Name = "dgvclient";
            this.dgvclient.Size = new System.Drawing.Size(348, 81);
            this.dgvclient.TabIndex = 3;



            this.dgvauto.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvauto.Location = new System.Drawing.Point(12, 272);
            this.dgvauto.Name = "dgvauto";
            this.dgvauto.Size = new System.Drawing.Size(348, 76);
            this.dgvauto.TabIndex = 4;



            this.textBox1.Location = new System.Drawing.Point(47, 148);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(100, 20);
            this.textBox1.TabIndex = 5;



            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(361, 568);
            this.Controls.Add(this.crystalReportViewer1);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.dgvauto);
            this.Controls.Add(this.dgvclient);
            this.Controls.Add(this.dgvmem);
            this.Controls.Add(this.dgvfact);
            this.Name = "Reporte";
            this.Text = "Reporte";
            this.Load += new System.EventHandler(this.Reporte_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvfact)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvmem)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvclient)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvauto)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvfact;
        private System.Windows.Forms.DataGridView dgvmem;
        private System.Windows.Forms.DataGridView dgvclient;
        private System.Windows.Forms.DataGridView dgvauto;
        private System.Windows.Forms.TextBox textBox1;
        public CrystalDecisions.Windows.Forms.CrystalReportViewer crystalReportViewer1;

    }
}