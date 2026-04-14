using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Colegio
{
    public partial class Eliminar_est : Form
    {
       
        public Eliminar_est()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //CODIGO PARA ELIMINAR ESTUDIANTE
            SqlConnection con = BDComun.ObtenerConexion();
            string query = "UPDATE Estudiante SET Estado_est = @Estado_est WHERE Ci_est = @Ci_est";
            SqlCommand comando = new SqlCommand(query, con);
            comando.Parameters.AddWithValue("@Ci_est", textBox1.Text);
            if (radioButton2.Checked == true)
            {
                int radioButton2 = 0;

                comando.Parameters.AddWithValue("@Estado_est", radioButton2);
            }
            comando.ExecuteNonQuery();
            MessageBox.Show("EL ESTUDIANTE A SIDO ELIMINADO");
            con.Close();
        }
        //VALIDACIONES CAJAS DE TEXTO
        private void Eliminar_est_Load(object sender, EventArgs e)
        {
            radioButton2.Checked = true;
        }

        private void textBox1_Enter(object sender, EventArgs e)
        {
            if (textBox1.Text == "CI")
            {
                textBox1.Text = "";
                textBox1.ForeColor = Color.White;

            }
        }

        private void textBox1_Leave(object sender, EventArgs e)
        {
            if (textBox1.Text == "")
            {
                textBox1.Text = "CI";
                textBox1.ForeColor = Color.White;

            }
        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar >= 33 && e.KeyChar <= 47) || (e.KeyChar >= 58 && e.KeyChar <= 255))
            {
                MessageBox.Show("Solo se permiten números", "Alerta", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                e.Handled = true;
                return;
            }
        }
    }
}
