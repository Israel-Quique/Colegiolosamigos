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
    public partial class primer : Form
    {
        public primer()
        {
            InitializeComponent();
        }
        public int Ci_est { get; set; }
        private void primer_Load(object sender, EventArgs e)
        {
            // TODO: esta línea de código carga datos en la tabla 'DsPrimer.Notas_primer' Puede moverla o quitarla según sea necesario.
            this.Notas_primerTableAdapter.Fill(this.DsPrimer.Notas_primer,Ci_est);

            this.reportViewer1.RefreshReport();
        }
    }
}
