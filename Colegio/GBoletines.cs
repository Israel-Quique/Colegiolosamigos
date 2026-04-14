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
    public partial class GBoletines : Form
    {
        public GBoletines()
        {
            InitializeComponent();
        }


        private void button1_Click(object sender, EventArgs e)
        {
            SqlConnection con = BDComun.ObtenerConexion();
            string query = "SELECT Ci_est FROM Estudiante WHERE Ci_est = @Ci_est";
                
            try
            {
                SqlCommand comando = new SqlCommand(query, con);
                comando.Parameters.AddWithValue("@Ci_est", txtCi.Text);
                primer Mostrar = new primer();
                Mostrar.Ci_est = Convert.ToInt32(txtCi.Text);
                Mostrar.ShowDialog();
                
            }
            catch
            {
                MessageBox.Show("PERSONA NO ENCONTRADA");
            }
            con.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            SqlConnection con = BDComun.ObtenerConexion();
            string query = "SELECT Ci_est FROM Estudiante WHERE Ci_est = @Ci_est";
            try
            {
                SqlCommand comando = new SqlCommand(query, con);
                comando.Parameters.AddWithValue("@Ci_est", txtCi.Text);
                segundo Mostrar = new segundo();
                Mostrar.Ci_est = Convert.ToInt32(txtCi.Text);
                Mostrar.ShowDialog();

            }
            catch
            {
                MessageBox.Show("PERSONA NO ENCONTRADA");
            }
            con.Close();
        }

        private void GBoletines_Load(object sender, EventArgs e)
        {

           // this.reportViewer1.RefreshReport();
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

        private void button3_Click(object sender, EventArgs e)
        {
            SqlConnection con = BDComun.ObtenerConexion();
            string query = "SELECT Ci_est FROM Estudiante WHERE Ci_est = @Ci_est";
            try
            {
                SqlCommand comando = new SqlCommand(query, con);
                comando.Parameters.AddWithValue("@Ci_est", txtCi.Text);
                tercero Mostrar = new tercero();
                Mostrar.Ci_est = Convert.ToInt32(txtCi.Text);
                Mostrar.ShowDialog();

            }
            catch
            {
                MessageBox.Show("PERSONA NO ENCONTRADA");
            }
            con.Close();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            SqlConnection con = BDComun.ObtenerConexion();
            string query = "SELECT Id_est,Ci_est FROM Estudiante WHERE Ci_est = @Ci_est";
            try
            {
                SqlCommand comando = new SqlCommand(query, con);
                comando.Parameters.AddWithValue("@Ci_est", txtCi.Text);
                SqlDataReader registro = comando.ExecuteReader();
                if (registro.Read())
                {
                    txtCi.Text = registro["Id_est"].ToString();
                    Final Mostrar = new Final();
                    Mostrar.Id_est = Convert.ToInt32(txtCi.Text);
                    txtCi.Text = registro["Ci_est"].ToString();
                    Mostrar.ShowDialog();      
                }
            }
            catch
            {
                MessageBox.Show("PERSONA NO ENCONTRADA");
            }
            con.Close();
        }

        private void textBox1_Enter(object sender, EventArgs e)
        {
            if (txtCi.Text == "CI.")
            {
                txtCi.Text = "";
                txtCi.ForeColor = Color.White;

            }
        }

        private void textBox1_Leave(object sender, EventArgs e)
        {
            if (txtCi.Text == "")
            {
                txtCi.Text = "CI.";
                txtCi.ForeColor = Color.White;

            }
        }
    }
}
