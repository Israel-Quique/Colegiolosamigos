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
using System.Speech.Synthesis;

namespace Colegio
{
    public partial class Agregar_est : Form
    {

        Clase_est objestudiante = new Clase_est();
       
        public Agregar_est()
        {
            InitializeComponent();
            label7.Visible = true;
            //cargar_datos();
        }
            

        private void button1_Click(object sender, EventArgs e)
        {
            //CODIGO PARA AGREGAR ESTUDIANTE
            SqlConnection con = BDComun.ObtenerConexion();
            string query = "SELECT Ci_est FROM Estudiante WHERE Ci_est = @Ci_est";
            try
            {
                SqlCommand comando = new SqlCommand(query, con);
                comando.Parameters.AddWithValue("@Ci_est", txtCi_est.Text);
                SqlDataReader registro = comando.ExecuteReader();
                if (registro.Read())
                {
                    MessageBox.Show(" YA HAY UN PERSONA REGISTRADA CON ESE NÚMERO DE CARNET");

                }
                else
                {
                    try
                    {
                        int radioButton1 = 1;
                        objestudiante.InsertarEstudiante(txtNom_est.Text, txtApp_est.Text, txtApm_est.Text, Convert.ToInt32(txtCi_est.Text),
                        comboBox2.Text, Convert.ToDateTime(dateTimePicker1.Text), comboBox3.Text, Convert.ToInt32(txtTel.Text), txtDire.Text,
                        Convert.ToInt32(radioButton1), Convert.ToInt32(comboBox1.SelectedValue));
                        MessageBox.Show("Se inserto correctamente");
                        ListarEstudiante();
                    }
                    catch
                    {
                        MessageBox.Show("DATOS INCORRECTOS");

                        if (txtNom_est.Text == "")
                        {
                            label7.Text = "NO ESTAN COMPLETOS LOS CAMPOS";
                        }
                        else
                        {
                            label7.Text = "";
                        }

                        if (txtCi_est.Text == "")
                        {
                            label7.Text = "NO ESTAN COMPLETOS LOS CAMPOS";
                        }
                        else
                        {
                            label7.Text = "";
                        }

                        if (comboBox2.Text == "")
                        {
                            label7.Text = "NO ESTAN COMPLETOS LOS CAMPOS";
                        }
                        else
                        {
                            label7.Text = "";
                        }

                        if (dateTimePicker1.Text == "")
                        {
                            label7.Text = "NO ESTAN COMPLETOS LOS CAMPOS";
                        }
                        else
                        {
                            label7.Text = "";
                        }

                        if (comboBox3.Text == "")
                        {
                            label7.Text = "NO ESTAN COMPLETOS LOS CAMPOS";
                        }
                        else
                        {
                            label7.Text = "";
                        }
                    }
                }
                
            }
            catch
            {
                MessageBox.Show("ERROR");
            }
            con.Close();
        }
        //LLENAR COMBOBOX
        private void ListarGrado()
        {
            //PARA LLENAR EL COMBOBOX
            Clase_est objProd = new Clase_est();
            comboBox1.DataSource = objProd.ListarGrado();
            comboBox1.DisplayMember = "Nom_grado";
            comboBox1.ValueMember = "Id_grado";
        }

        private void Agregar_est_Load(object sender, EventArgs e)
        {
            radioButton1.Checked = true;
            label7.Visible = true;
            ListarGrado();
            ListarEstudiante();
        }

        private void ListarEstudiante()
        {
           Clase_est objprod = new Clase_est();
            
        }
        //VALIDACIONES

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

        private void txtDire_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar >= 33 && e.KeyChar <= 64) || (e.KeyChar >= 91 && e.KeyChar <= 96) || (e.KeyChar >= 123 && e.KeyChar <= 255))
            {
                MessageBox.Show("Solo Letras", "Alerta", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                e.Handled = true;
                return;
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

        private void txtNom_est_TextChanged(object sender, EventArgs e)
        {
            txtNom_est.Text = System.Globalization.CultureInfo.CurrentCulture.TextInfo.ToTitleCase(txtNom_est.Text);
            txtNom_est.SelectionStart = txtNom_est.Text.Length;

        }

        private void txtApp_est_TextChanged(object sender, EventArgs e)
        {
            txtApp_est.Text = System.Globalization.CultureInfo.CurrentCulture.TextInfo.ToTitleCase(txtApp_est.Text);
            txtApp_est.SelectionStart = txtNom_est.Text.Length;
        }

        private void txtApm_est_TextChanged(object sender, EventArgs e)
        {
            txtApm_est.Text = System.Globalization.CultureInfo.CurrentCulture.TextInfo.ToTitleCase(txtApm_est.Text);
            txtApm_est.SelectionStart = txtNom_est.Text.Length;
        }

        private void txtDire_TextChanged(object sender, EventArgs e)
        {
            txtDire.Text = System.Globalization.CultureInfo.CurrentCulture.TextInfo.ToTitleCase(txtDire.Text);
            txtDire.SelectionStart = txtNom_est.Text.Length;
        }
    }
}
