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
using Colegio.CAPADATOS;

namespace Colegio
{
    public partial class Modificar_est : Form
    {
        //CONEXION CON SQL 
        
        public Modificar_est()
        {
            InitializeComponent();
            cargar_datos();
    }
    public void cargar_datos()
    {
            //LLENAR LOS COMBOBOX
            SqlConnection con = BDComun.ObtenerConexion();
            SqlCommand cmd = new SqlCommand("SELECT Id_grado,Nom_grado FROM Grado", con);
        SqlDataAdapter da = new SqlDataAdapter(cmd);
        DataTable dt = new DataTable();
        da.Fill(dt);
        con.Close();
        DataRow fila = dt.NewRow();
        fila["Nom_grado"] = "Seleciona un curso";
        dt.Rows.InsertAt(fila, 0);
        comboBox1.ValueMember = "Id_grado";
        comboBox1.DisplayMember = "Nom_grado";
        comboBox1.DataSource = dt;
    }
    private void button1_Click(object sender, EventArgs e)
        {
            SqlConnection con = BDComun.ObtenerConexion();
            //CODIGO PARA MODIFICAR
            string query = "UPDATE Estudiante SET Nombre_est = @Nombre_est , App_est = @App_est , Apm_est = @Apm_est , Ci_est = @Ci_est , Depto_est = @Depto_est , Fecha_nacimiento = @Fecha_nacimiento , Genero_est = @Genero_est , telefono = @telefono , Direccion_est = @Direccion_est , Id_grado = @Id_grado WHERE Id_est = @Id_est";
            try
            {
                SqlCommand coman = new SqlCommand(query, con);
                coman.Parameters.AddWithValue("@Id_est", txt_id.Text);
                coman.Parameters.AddWithValue("@Nombre_est", txtNom_est.Text);
                coman.Parameters.AddWithValue("@App_est", txtApp_est.Text);
                coman.Parameters.AddWithValue("@Apm_est", txtApm_est.Text);
                coman.Parameters.AddWithValue("@Ci_est", txtCi_est.Text);
                coman.Parameters.AddWithValue("@Depto_est", comboBox2.Text);
                coman.Parameters.AddWithValue("@Fecha_nacimiento", Convert.ToDateTime(dateTimePicker1.Text));
                coman.Parameters.AddWithValue("@Genero_est", comboBox3.Text);
                coman.Parameters.AddWithValue("@telefono", txtTel.Text);
                coman.Parameters.AddWithValue("@Direccion_est", txtDire.Text);
                coman.Parameters.AddWithValue("@Id_grado", comboBox1.SelectedValue);
                coman.ExecuteNonQuery();
                con.Close();
                MessageBox.Show("EL ESTUDIANTE " + " " + txtNom_est.Text.ToUpper() + " " + txtApp_est.Text.ToUpper() + " " + "A SIDO MODIFICADO");
            }
            catch
            {
                MessageBox.Show("ERROR");
            }
        }

        private void ListarEstudiante()
        {
            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            
            SqlConnection con = BDComun.ObtenerConexion();
            //CODIGO PARA BUSCAR DATOS Y LLENAR EN LA CAJA DE TEXTO
            SqlCommand comando = new SqlCommand("SELECT * FROM Estudiante,Grado WHERE Ci_est = @Ci_est", con);
            comando.Parameters.AddWithValue("@Ci_est", txtCi_est.Text);
            try
            {
                SqlDataReader registro = comando.ExecuteReader();
                if (registro.Read())
                {
                    txt_id.Text = registro["Id_est"].ToString();
                    txtNom_est.Text = registro["Nombre_est"].ToString();
                    txtApp_est.Text = registro["App_est"].ToString();
                    txtApm_est.Text = registro["Apm_est"].ToString();
                    txtCi_est.Text = registro["Ci_est"].ToString();
                    comboBox2.Text = registro["Depto_est"].ToString();
                    dateTimePicker1.Text = registro["Fecha_nacimiento"].ToString();
                    comboBox3.Text = registro["Genero_est"].ToString();
                    txtTel.Text = registro["telefono"].ToString();
                    txtDire.Text = registro["Direccion_est"].ToString();

                    comboBox1.Text = registro["Nom_grado"].ToString();
                    label17.Visible = false;
                    pictureBox2.Visible = false;
                    txtNom_est.Enabled = true;
                    txtApp_est.Enabled = true;
                    txtApm_est.Enabled = true;
                    txtTel.Enabled = true;
                    comboBox1.Enabled = true;
                    comboBox2.Enabled = true;
                    comboBox3.Enabled = true;
                    dateTimePicker1.Enabled = true;
                    txtDire.Enabled = true;
                }
                else
                {
                    MessageBox.Show("EL ESTUDIANTE CON CARNET " + txtCi_est.Text + " NO SE PUDO ENCONTRAR");
                }
            }
            catch
            {
                MessageBox.Show("ERROR");
            }
           
            con.Close();
        }
        //VALIDACIONES
        private void txt_id_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar >= 33 && e.KeyChar <= 47) || (e.KeyChar >= 58 && e.KeyChar <= 255))
            {
                MessageBox.Show("Solo numeros", "Alerta", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                e.Handled = true;
                return;
            }
        }

        private void txtNom_est_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar >= 33 && e.KeyChar <= 64) || (e.KeyChar >= 91 && e.KeyChar <= 96) || (e.KeyChar >= 123 && e.KeyChar <= 255))
            {
                MessageBox.Show("Solo Letras", "Alerta", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                e.Handled = true;
                return;
            }
        }

        private void txtApp_est_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar >= 33 && e.KeyChar <= 64) || (e.KeyChar >= 91 && e.KeyChar <= 96) || (e.KeyChar >= 123 && e.KeyChar <= 255))
            {
                MessageBox.Show("Solo Letras", "Alerta", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                e.Handled = true;
                return;
            }
        }

        private void txtApm_est_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar >= 33 && e.KeyChar <= 64) || (e.KeyChar >= 91 && e.KeyChar <= 96) || (e.KeyChar >= 123 && e.KeyChar <= 255))
            {
                MessageBox.Show("Solo Letras", "Alerta", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                e.Handled = true;
                return;
            }
        }

        private void txtFn_est_KeyPress(object sender, KeyPressEventArgs e)
        {/*
            if ((e.KeyChar >= 33 && e.KeyChar <= 47) || (e.KeyChar >= 58 && e.KeyChar <= 255))
            {
                MessageBox.Show("Solo numeros", "Alerta", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                e.Handled = true;
                return;
            }*/
        }

        private void Modificar_est_Load(object sender, EventArgs e)
        {
            ListarEstudiante();
            //BLOQUEAR LAS CAJAS DE TEXTO
            label17.Text = "POR FAVOR INGRESE SU CARNET";
            txtNom_est.Enabled = false;
            txtApp_est.Enabled = false;
            txtApm_est.Enabled = false;
            txtTel.Enabled = false;
            comboBox1.Enabled = false;
            comboBox2.Enabled = false;
            comboBox3.Enabled = false;
            dateTimePicker1.Enabled = false;
            txtDire.Enabled = false;
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void txtNom_est_Enter(object sender, EventArgs e)
        {
            if (txtNom_est.Text == "Nombre")
            {
                txtNom_est.Text = "";
                txtNom_est.ForeColor = Color.White;

            }
        }

        private void txtNom_est_Leave(object sender, EventArgs e)
        {
            if (txtNom_est.Text == "")
            {
                txtNom_est.Text = "Nombre";
                txtNom_est.ForeColor = Color.White;

            }
        }

        private void txtApp_est_Enter(object sender, EventArgs e)
        {
            if (txtApp_est.Text == "Apellido Paterno")
            {
                txtApp_est.Text = "";
                txtApp_est.ForeColor = Color.White;

            }
        }

        private void txtApp_est_Leave(object sender, EventArgs e)
        {
            if (txtApp_est.Text == "")
            {
                txtApp_est.Text = "Apellido Paterno";
                txtApp_est.ForeColor = Color.White;

            }
        }

        private void txtApm_est_Enter(object sender, EventArgs e)
        {
            if (txtApm_est.Text == "Apellido Materno")
            {
                txtApm_est.Text = "";
                txtApm_est.ForeColor = Color.White;

            }
        }

        private void txtApm_est_Leave(object sender, EventArgs e)
        {
            if (txtApm_est.Text == "")
            {
                txtApm_est.Text = "Apellido Materno";
                txtApm_est.ForeColor = Color.White;

            }
        }

        private void txtCi_est_Enter(object sender, EventArgs e)
        {
            if (txtCi_est.Text == "CI")
            {
                txtCi_est.Text = "";
                txtCi_est.ForeColor = Color.White;

            }
        }

        private void txtCi_est_Leave(object sender, EventArgs e)
        {
            if (txtCi_est.Text == "")
            {
                txtCi_est.Text = "CI";
                txtCi_est.ForeColor = Color.White;

            }
        }

        private void txtTel_Enter(object sender, EventArgs e)
        {
            if (txtTel.Text == "Telefono")
            {
                txtTel.Text = "";
                txtTel.ForeColor = Color.White;

            }
        }

        private void txtTel_Leave(object sender, EventArgs e)
        {
            if (txtTel.Text == "")
            {
                txtTel.Text = "Telefono";
                txtTel.ForeColor = Color.White;

            }
        }

        private void txtDire_Enter(object sender, EventArgs e)
        {
            if (txtDire.Text == "Dirección")
            {
                txtDire.Text = "";
                txtDire.ForeColor = Color.White;

            }
        }

        private void txtDire_Leave(object sender, EventArgs e)
        {
            if (txtDire.Text == "")
            {
                txtDire.Text = "Dirección";
                txtDire.ForeColor = Color.White;

            }
        }

        private void txtCi_est_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar >= 33 && e.KeyChar <= 47) || (e.KeyChar >= 58 && e.KeyChar <= 255))
            {
                MessageBox.Show("Solo se permiten números", "Alerta", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                e.Handled = true;
                return;
            }
        }

        private void txtTel_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar >= 33 && e.KeyChar <= 47) || (e.KeyChar >= 58 && e.KeyChar <= 255))
            {
                MessageBox.Show("Solo se permiten números", "Alerta", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                e.Handled = true;
                return;
            }
        }

        private void txtDire_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar >= 33 && e.KeyChar <= 64) || (e.KeyChar >= 91 && e.KeyChar <= 96) || (e.KeyChar >= 123 && e.KeyChar <= 255))
            {
                MessageBox.Show("Solo Letras", "Alerta", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                e.Handled = true;
                return;
            }
        }

        private void txtNom_est_TextChanged(object sender, EventArgs e)
        {
            txtNom_est.Text = System.Globalization.CultureInfo.CurrentCulture.TextInfo.ToTitleCase(txtNom_est.Text);
            txtNom_est.SelectionStart = txtNom_est.Text.Length;
        }

        private void txtApp_est_TextChanged(object sender, EventArgs e)
        {
            txtApp_est.Text = System.Globalization.CultureInfo.CurrentCulture.TextInfo.ToTitleCase(txtApp_est.Text);
            txtApp_est.SelectionStart = txtApp_est.Text.Length;
        }

        private void txtApm_est_TextChanged(object sender, EventArgs e)
        {
            txtApm_est.Text = System.Globalization.CultureInfo.CurrentCulture.TextInfo.ToTitleCase(txtApm_est.Text);
            txtApm_est.SelectionStart = txtApm_est.Text.Length;
        }

        private void txtDire_TextChanged(object sender, EventArgs e)
        {
            txtApm_est.Text = System.Globalization.CultureInfo.CurrentCulture.TextInfo.ToTitleCase(txtApm_est.Text);
            txtApm_est.SelectionStart = txtApm_est.Text.Length;
        }
    }
}
