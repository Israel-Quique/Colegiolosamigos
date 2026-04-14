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
    public partial class Eliminar_prof : Form
    {
       
        public Eliminar_prof()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //CODIGO PARA ELIMINAR DOCENTE
            SqlConnection con = BDComun.ObtenerConexion();
            try
            { 
                string query = "UPDATE Usuarios SET Estado_usu = @Estado WHERE Id_cargo > 1 and Ci_usu = @Ci_usu";
      
                SqlCommand comando = new SqlCommand(query, con);
            
                comando.Parameters.AddWithValue("@Ci_usu", textBox1.Text);

                if (radioButton1.Checked == true)
                {
                    int radioButton1 = 0;


                    comando.Parameters.AddWithValue("@Estado", radioButton1);

                }
                comando.ExecuteNonQuery();
                MessageBox.Show("EL PROFESOR A SIDO ELIMINADO");
                con.Close();
            }
            catch
            {
                MessageBox.Show("No SE PUDO ELIMINAR");
            }

        }
        //VALIDACIONES 
        private void Eliminar_prof_Load(object sender, EventArgs e)
        {
            radioButton1.Checked = true;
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

        private void iconcerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void iconmini_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }
    }
}
