namespace Colegio
{
    partial class segundo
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
            this.Notas_segundoBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.DsSegundo = new Colegio.DsSegundo();
            this.reportViewer1 = new Microsoft.Reporting.WinForms.ReportViewer();
            this.Notas_segundoTableAdapter = new Colegio.DsSegundoTableAdapters.Notas_segundoTableAdapter();
            ((System.ComponentModel.ISupportInitialize)(this.Notas_segundoBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.DsSegundo)).BeginInit();
            this.SuspendLayout();
            // 
            // Notas_segundoBindingSource
            // 
            this.Notas_segundoBindingSource.DataMember = "Notas_segundo";
            this.Notas_segundoBindingSource.DataSource = this.DsSegundo;
            // 
            // DsSegundo
            // 
            this.DsSegundo.DataSetName = "DsSegundo";
            this.DsSegundo.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // reportViewer1
            // 
            this.reportViewer1.Dock = System.Windows.Forms.DockStyle.Fill;
            reportDataSource1.Name = "DataSet1";
            reportDataSource1.Value = this.Notas_segundoBindingSource;
            this.reportViewer1.LocalReport.DataSources.Add(reportDataSource1);
            this.reportViewer1.LocalReport.ReportEmbeddedResource = "Colegio.Rpsegundo.rdlc";
            this.reportViewer1.Location = new System.Drawing.Point(0, 0);
            this.reportViewer1.Name = "reportViewer1";
            this.reportViewer1.ServerReport.BearerToken = null;
            this.reportViewer1.Size = new System.Drawing.Size(602, 450);
            this.reportViewer1.TabIndex = 0;
            // 
            // Notas_segundoTableAdapter
            // 
            this.Notas_segundoTableAdapter.ClearBeforeFill = true;
            // 
            // segundo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(602, 450);
            this.Controls.Add(this.reportViewer1);
            this.Name = "segundo";
            this.Load += new System.EventHandler(this.segundo_Load);
            ((System.ComponentModel.ISupportInitialize)(this.Notas_segundoBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.DsSegundo)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Microsoft.Reporting.WinForms.ReportViewer reportViewer1;
        private System.Windows.Forms.BindingSource Notas_segundoBindingSource;
        private DsSegundo DsSegundo;
        private DsSegundoTableAdapters.Notas_segundoTableAdapter Notas_segundoTableAdapter;
    }
}