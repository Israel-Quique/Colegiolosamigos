namespace Colegio
{
    partial class tercero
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
            this.Notas_terceroBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.DsTercero = new Colegio.DsTercero();
            this.reportViewer1 = new Microsoft.Reporting.WinForms.ReportViewer();
            this.Notas_terceroTableAdapter = new Colegio.DsTerceroTableAdapters.Notas_terceroTableAdapter();
            ((System.ComponentModel.ISupportInitialize)(this.Notas_terceroBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.DsTercero)).BeginInit();
            this.SuspendLayout();
            // 
            // Notas_terceroBindingSource
            // 
            this.Notas_terceroBindingSource.DataMember = "Notas_tercero";
            this.Notas_terceroBindingSource.DataSource = this.DsTercero;
            // 
            // DsTercero
            // 
            this.DsTercero.DataSetName = "DsTercero";
            this.DsTercero.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // reportViewer1
            // 
            this.reportViewer1.Dock = System.Windows.Forms.DockStyle.Fill;
            reportDataSource1.Name = "DataSet1";
            reportDataSource1.Value = this.Notas_terceroBindingSource;
            this.reportViewer1.LocalReport.DataSources.Add(reportDataSource1);
            this.reportViewer1.LocalReport.ReportEmbeddedResource = "Colegio.Rptercero.rdlc";
            this.reportViewer1.Location = new System.Drawing.Point(0, 0);
            this.reportViewer1.Name = "reportViewer1";
            this.reportViewer1.ServerReport.BearerToken = null;
            this.reportViewer1.Size = new System.Drawing.Size(602, 450);
            this.reportViewer1.TabIndex = 0;
            // 
            // Notas_terceroTableAdapter
            // 
            this.Notas_terceroTableAdapter.ClearBeforeFill = true;
            // 
            // tercero
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(602, 450);
            this.Controls.Add(this.reportViewer1);
            this.Name = "tercero";
            this.Load += new System.EventHandler(this.tercero_Load);
            ((System.ComponentModel.ISupportInitialize)(this.Notas_terceroBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.DsTercero)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Microsoft.Reporting.WinForms.ReportViewer reportViewer1;
        private System.Windows.Forms.BindingSource Notas_terceroBindingSource;
        private DsTercero DsTercero;
        private DsTerceroTableAdapters.Notas_terceroTableAdapter Notas_terceroTableAdapter;
    }
}