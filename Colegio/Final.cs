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
    public partial class Final : Form
    {
        public Final()
        {
            InitializeComponent();
        }
        public int Id_est { get; set; }
        private void Final_Load(object sender, EventArgs e)
        {
            // TODO: esta línea de código carga datos en la tabla 'DsFinal.NotaPf' Puede moverla o quitarla según sea necesario.
            this.NotaPfTableAdapter.Fill(this.DsFinal.NotaPf,Id_est);

            this.reportViewer1.RefreshReport();
        }
    }
}
