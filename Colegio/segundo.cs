using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Colegio
{
    public partial class segundo : Form
    {
        public segundo()
        {
            InitializeComponent();
        }
        public int Ci_est { get; set; }
        private void segundo_Load(object sender, EventArgs e)
        {
            // TODO: esta línea de código carga datos en la tabla 'DsSegundo.Notas_segundo' Puede moverla o quitarla según sea necesario.
            this.Notas_segundoTableAdapter.Fill(this.DsSegundo.Notas_segundo,Ci_est);

            this.reportViewer1.RefreshReport();
        }
    }
}
