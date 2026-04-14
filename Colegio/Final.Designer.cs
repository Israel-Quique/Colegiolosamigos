namespace Colegio
{
    partial class Final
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
            Microsoft.Reporting.WinForms.ReportDataSource reportDataSource1 = new Microsoft.Reporting.WinForms.ReportDataSource();
            this.NotaPfBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.DsFinal = new Colegio.DsFinal();
            this.reportViewer1 = new Microsoft.Reporting.WinForms.ReportViewer();
            this.NotaPfTableAdapter = new Colegio.DsFinalTableAdapters.NotaPfTableAdapter();
            ((System.ComponentModel.ISupportInitialize)(this.NotaPfBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.DsFinal)).BeginInit();
            this.SuspendLayout();
            // 
            // NotaPfBindingSource
            // 
            this.NotaPfBindingSource.DataMember = "NotaPf";
            this.NotaPfBindingSource.DataSource = this.DsFinal;
            // 
            // DsFinal
            // 
            this.DsFinal.DataSetName = "DsFinal";
            this.DsFinal.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // reportViewer1
            // 
            this.reportViewer1.Dock = System.Windows.Forms.DockStyle.Fill;
            reportDataSource1.Name = "DataSet1";
            reportDataSource1.Value = this.NotaPfBindingSource;
            this.reportViewer1.LocalReport.DataSources.Add(reportDataSource1);
            this.reportViewer1.LocalReport.ReportEmbeddedResource = "Colegio.Rptfinalrdlc.rdlc";
            this.reportViewer1.Location = new System.Drawing.Point(0, 0);
            this.reportViewer1.Name = "reportViewer1";
            this.reportViewer1.ServerReport.BearerToken = null;
            this.reportViewer1.Size = new System.Drawing.Size(602, 450);
            this.reportViewer1.TabIndex = 0;
            // 
            // NotaPfTableAdapter
            // 
            this.NotaPfTableAdapter.ClearBeforeFill = true;
            // 
            // Final
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(602, 450);
            this.Controls.Add(this.reportViewer1);
            this.Name = "Final";
            this.Load += new System.EventHandler(this.Final_Load);
            ((System.ComponentModel.ISupportInitialize)(this.NotaPfBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.DsFinal)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Microsoft.Reporting.WinForms.ReportViewer reportViewer1;
        private System.Windows.Forms.BindingSource NotaPfBindingSource;
        private DsFinal DsFinal;
        private DsFinalTableAdapters.NotaPfTableAdapter NotaPfTableAdapter;
    }
}