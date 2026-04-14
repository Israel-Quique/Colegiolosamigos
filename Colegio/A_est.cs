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
    public partial class A_est : Form
    {

        
        public A_est()
        {
            InitializeComponent();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            //Codigo para eliminar estudiante

            SqlConnection con = BDComun.ObtenerConexion();
            string query = "UPDATE Estudiante SET Estado_est = @Estado_est WHERE Ci_est = @Ci_est";
            SqlCommand comando = new SqlCommand(query, con);
            comando.Parameters.AddWithValue("@Ci_est", textBox1.Text);
            if (radioButton1.Checked == true)
            {
                int radioButton1 = 1;

                comando.Parameters.AddWithValue("@Estado_est", radioButton1);
            }
            comando.ExecuteNonQuery();
            MessageBox.Show("EL ESTUDIANTE A SIDO ACTIVADO");
            con.Close();
        }

        private void A_est_Load(object sender, EventArgs e)
        {
            //activar el radio buton
            radioButton1.Checked = true;
        }
        //Validaciones
        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar >= 33 && e.KeyChar <= 47) || (e.KeyChar >= 58 && e.KeyChar <= 255))
            {
                MessageBox.Show("Solo se permiten números", "Alerta", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                e.Handled = true;
                return;
            }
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
    }
}
