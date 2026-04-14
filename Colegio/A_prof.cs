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
    public partial class A_prof : Form
    {
     
        public A_prof()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // CODIGO PARA ELIMINAR ESTUDIANTE
            SqlConnection con = BDComun.ObtenerConexion();
            string query = "UPDATE Usuarios SET Estado_usu = @Estado_usu WHERE Ci_usu = @Ci_usu";
                SqlCommand comando = new SqlCommand(query, con);
                comando.Parameters.AddWithValue("@Ci_usu", textBox1.Text);
            if (radioButton1.Checked == true)
            {
                int radioButton1 = 1;


                comando.Parameters.AddWithValue("@Estado_usu", radioButton1);

            }
            comando.ExecuteNonQuery();
            MessageBox.Show("EL PROFESOR A SIDO ACTIVADO");
            con.Close();
            
        }

        private void A_prof_Load(object sender, EventArgs e)
        {
            //ACTIVAR RADIO BUTTON
            radioButton1.Checked = true;
        }
        //VALIDACIONES DE CAJAS DE TEXTO
        private void A_prof_KeyPress(object sender, KeyPressEventArgs e)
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
