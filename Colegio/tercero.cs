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
    public partial class tercero : Form
    {
        public tercero()
        {
            InitializeComponent();
        }
        public int Ci_est { get; set; }
        private void tercero_Load(object sender, EventArgs e)
        {
            // TODO: esta línea de código carga datos en la tabla 'DsTercero.Notas_tercero' Puede moverla o quitarla según sea necesario.
            this.Notas_terceroTableAdapter.Fill(this.DsTercero.Notas_tercero,Ci_est);

            this.reportViewer1.RefreshReport();
        }
    }
}
