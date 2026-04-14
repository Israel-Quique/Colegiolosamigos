namespace Colegio
{
    partial class primer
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
            this.Notas_primerBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.DsPrimer = new Colegio.DsPrimer();
            this.reportViewer1 = new Microsoft.Reporting.WinForms.ReportViewer();
            this.Notas_primerTableAdapter = new Colegio.DsPrimerTableAdapters.Notas_primerTableAdapter();
            ((System.ComponentModel.ISupportInitialize)(this.Notas_primerBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.DsPrimer)).BeginInit();
            this.SuspendLayout();
            // 
            // Notas_primerBindingSource
            // 
            this.Notas_primerBindingSource.DataMember = "Notas_primer";
            this.Notas_primerBindingSource.DataSource = this.DsPrimer;
            // 
            // DsPrimer
            // 
            this.DsPrimer.DataSetName = "DsPrimer";
            this.DsPrimer.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // reportViewer1
            // 
            this.reportViewer1.Dock = System.Windows.Forms.DockStyle.Fill;
            reportDataSource1.Name = "DataSet1";
            reportDataSource1.Value = this.Notas_primerBindingSource;
            this.reportViewer1.LocalReport.DataSources.Add(reportDataSource1);
            this.reportViewer1.LocalReport.ReportEmbeddedResource = "Colegio.Rpprimer.rdlc";
            this.reportViewer1.Location = new System.Drawing.Point(0, 0);
            this.reportViewer1.Name = "reportViewer1";
            this.reportViewer1.ServerReport.BearerToken = null;
            this.reportViewer1.Size = new System.Drawing.Size(602, 450);
            this.reportViewer1.TabIndex = 0;
            // 
            // Notas_primerTableAdapter
            // 
            this.Notas_primerTableAdapter.ClearBeforeFill = true;
            // 
            // primer
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(602, 450);
            this.Controls.Add(this.reportViewer1);
            this.Name = "primer";
            this.Load += new System.EventHandler(this.primer_Load);
            ((System.ComponentModel.ISupportInitialize)(this.Notas_primerBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.DsPrimer)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Microsoft.Reporting.WinForms.ReportViewer reportViewer1;
        private System.Windows.Forms.BindingSource Notas_primerBindingSource;
        private DsPrimer DsPrimer;
        private DsPrimerTableAdapters.Notas_primerTableAdapter Notas_primerTableAdapter;
    }
}