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
    public partial class Añadir_prof : Form
    {
        public Añadir_prof()
        {
            InitializeComponent();
            cargar_datos();
            cargar_dato();
        }
        public void cargar_datos()
        {
            SqlConnection con = BDComun.ObtenerConexion();
            SqlCommand cmd = new SqlCommand("SELECT Id_mate,Nombre_materia FROM Materia", con);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            con.Close();
            DataRow fila = dt.NewRow();
            fila["Nombre_materia"] = "Seleciona un curso";
            dt.Rows.InsertAt(fila, 0);
            comboBox4.ValueMember = "Id_mate";
            comboBox4.DisplayMember = "Nombre_materia";
            comboBox4.DataSource = dt;
        }
        public void cargar_dato()
        {
            SqlConnection con = BDComun.ObtenerConexion();
            SqlCommand cmd = new SqlCommand("SELECT Id_cargo,Nom_cargo FROM Cargo where Id_cargo = 2", con);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            con.Close();
            DataRow fila = dt.NewRow();
            fila["Nom_cargo"] = "Selecione un cargo";
            dt.Rows.InsertAt(fila, 0);
            comboBox2.ValueMember = "Id_cargo";
            comboBox2.DisplayMember = "Nom_cargo";
            comboBox2.DataSource = dt;
        }
        private void button1_Click(object sender, EventArgs e)
        {
            //CODIGO PARA AGREGAR LOGIN
            string cadena = txtNom.Text;

            char c = cadena[0];

            string cad = txtApp.Text;

            char a = cad[0];

            string cade = txtApm.Text;

            char d = cade[0];


            txtlog.Text = (a.ToString() + d.ToString() + c.ToString() + txtCi.Text);
            //CODIGO PARA AÑADIR PROFESOR
            SqlConnection con = BDComun.ObtenerConexion();
            SqlCommand comando = new SqlCommand("SELECT Ci_usu FROM Usuarios WHERE Ci_usu = @Ci_usu", con);
            comando.Parameters.AddWithValue("@Ci_usu", txtCi.Text);
            SqlDataReader registro = comando.ExecuteReader();
            if (registro.Read())
            {
                MessageBox.Show(" YA HAY UN PERSONA REGISTRADA CON ESE NÚMERO DE CARNET");

            }
            else
            {
                registro.Close();
                string query = "INSERT INTO Usuarios (Nom_usu,App_usu,Apm_usu,Ci_usu,Depto_usu,Fecha_nacimiento,Fecha_ingreso,Genero_usu,Direccion_usu,Correo_usu,telefono,Login_usu,Paswword,Estado_usu,Id_cargo,Id_mate) VALUES (@Nom_usu,@App_usu,@Apm_usu,@Ci_usu,@Depto_usu,@Fecha_nacimiento,@Fecha_ingreso,@Genero_usu,@Direccion_usu,@Correo_usu,@telefono,@Login_usu,@Paswword,@Estado_usu,@Id_cargo,@Id_mate)";
                SqlCommand coman = new SqlCommand(query, con);
                if (this.txtpass.TextLength > 8)
                {

                    coman.Parameters.AddWithValue("@Nom_usu", txtNom.Text);
                    coman.Parameters.AddWithValue("@App_usu", txtApp.Text);
                    coman.Parameters.AddWithValue("@Apm_usu", txtApm.Text);
                    coman.Parameters.AddWithValue("@Ci_usu", txtCi.Text);
                    coman.Parameters.AddWithValue("@Depto_usu", comboBox1.Text);
                    coman.Parameters.AddWithValue("@Fecha_nacimiento", Convert.ToDateTime(dateTimePicker1.Text));
                    coman.Parameters.AddWithValue("@Fecha_ingreso", Convert.ToDateTime(dateTimePicker2.Text));
                    coman.Parameters.AddWithValue("@Genero_usu", comboBox3.Text);
                    coman.Parameters.AddWithValue("@telefono", @txttelefono.Text);
                    coman.Parameters.AddWithValue("@Direccion_usu", txtdire.Text);
                    coman.Parameters.AddWithValue("@Correo_usu", txtcor.Text);
                    coman.Parameters.AddWithValue("@Login_usu", txtlog.Text);
                    coman.Parameters.AddWithValue("@Id_cargo", comboBox2.SelectedValue);
                    coman.Parameters.AddWithValue("@Id_mate", comboBox4.SelectedValue);
                    coman.Parameters.AddWithValue("@Paswword", txtpass.Text);
                    if (radioButton1.Checked == true)
                    {
                        int radioButton1 = 1;
                        coman.Parameters.AddWithValue("@Estado_usu", radioButton1);
                    }

                    coman.ExecuteNonQuery();
                    MessageBox.Show("EL PROFESOR " + " " + txtNom.Text.ToUpper() + " " + txtApp.Text.ToUpper() + " " + "A SIDO REGISTRADO");

                    MessageBox.Show("Tiene que llenar todos los campos");
                }
                else
                {
                    MessageBox.Show("MINIMO DE 8 CARACTERES");
                }
                con.Close();
            }

        }
        //VALIDACIONES
        private void txtNom_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar >= 33 && e.KeyChar <= 64) || (e.KeyChar >= 91 && e.KeyChar <= 96) || (e.KeyChar >= 123 && e.KeyChar <= 255))
            {
                MessageBox.Show("Solo Letras", "Alerta", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                e.Handled = true;
                return;
            }
        }

        private void txtApp_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar >= 33 && e.KeyChar <= 64) || (e.KeyChar >= 91 && e.KeyChar <= 96) || (e.KeyChar >= 123 && e.KeyChar <= 255))
            {
                MessageBox.Show("Solo Letras", "Alerta", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                e.Handled = true;
                return;
            }
        }

        private void txtApm_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar >= 33 && e.KeyChar <= 64) || (e.KeyChar >= 91 && e.KeyChar <= 96) || (e.KeyChar >= 123 && e.KeyChar <= 255))
            {
                MessageBox.Show("Solo Letras", "Alerta", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                e.Handled = true;
                return;
            }
        }

        private void txtCi_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar >= 33 && e.KeyChar <= 47) || (e.KeyChar >= 58 && e.KeyChar <= 255))
            {
                MessageBox.Show("Solo numeros", "Alerta", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                e.Handled = true;
                return;
            }
        }

        private void txtdepto_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar >= 33 && e.KeyChar <= 64) || (e.KeyChar >= 91 && e.KeyChar <= 96) || (e.KeyChar >= 123 && e.KeyChar <= 255))
            {
                MessageBox.Show("Solo Letras", "Alerta", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                e.Handled = true;
                return;
            }
        }

        private void txtdire_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar >= 33 && e.KeyChar <= 64) || (e.KeyChar >= 91 && e.KeyChar <= 96) || (e.KeyChar >= 123 && e.KeyChar <= 255))
            {
                MessageBox.Show("Solo Letras", "Alerta", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                e.Handled = true;
                return;
            }
        }

        private void txtgen_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar >= 33 && e.KeyChar <= 64) || (e.KeyChar >= 91 && e.KeyChar <= 96) || (e.KeyChar >= 123 && e.KeyChar <= 255))
            {
                MessageBox.Show("Solo Letras", "Alerta", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                e.Handled = true;
                return;
            }
        }
        
        private void Añadir_prof_Load(object sender, EventArgs e)
        {
            txtlog.Enabled = false;
            radioButton1.Checked = true;
            radioButton1.Visible = false;

        }

        private void txtpass_Enter(object sender, EventArgs e)
        {
            if (txtpass.Text == "PASSWORD")
            {
                txtpass.Text = "";
                txtpass.ForeColor = Color.DimGray;
                txtpass.UseSystemPasswordChar = true;
            }
        }

        private void txtpass_Leave(object sender, EventArgs e)
        {
            if (txtpass.Text == "")
            {
                txtpass.Text = "PASSWORD";
                txtpass.ForeColor = Color.DimGray;
                txtpass.UseSystemPasswordChar = false;
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            if (txtpass.UseSystemPasswordChar == false)
            {
                txtpass.UseSystemPasswordChar = true;
            }
            else
            {
                txtpass.UseSystemPasswordChar = false;
            }
        }

        private void txttelefono_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar >= 33 && e.KeyChar <= 47) || (e.KeyChar >= 58 && e.KeyChar <= 255))
            {
                MessageBox.Show("Solo numeros", "Alerta", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                e.Handled = true;
                return;
            }
        }

        private void txtcor_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar >= 33 && e.KeyChar <= 45) || (e.KeyChar >= 91 && e.KeyChar <= 96) || (e.KeyChar >= 123 && e.KeyChar <= 255))
            {
                MessageBox.Show("Error", "Alerta", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                e.Handled = true;
                return;
            }
        }

        private void txtpass_TextChanged(object sender, EventArgs e)
        {
            if (txtpass.Text == "")
            {
                label18.Text = "UTILICÉ ALMENOS UNA LETRA MAYÚSCULA";
            }
            else
            {
                label18.Text = "";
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

        private void txtNom_Enter(object sender, EventArgs e)
        {
            if (txtNom.Text == "Nombre")
            {
                txtNom.Text = "";
                txtNom.ForeColor = Color.White;

            }
        }

        private void txtNom_Leave(object sender, EventArgs e)
        {
            if (txtNom.Text == "")
            {
                txtNom.Text = "Nombre";
                txtNom.ForeColor = Color.White;

            }
        }

        private void txtApp_Enter(object sender, EventArgs e)
        {
            if (txtApp.Text == "Apellido Paterno")
            {
                txtApp.Text = "";
                txtApp.ForeColor = Color.White;

            }
        }

        private void txtApp_Leave(object sender, EventArgs e)
        {
            if (txtApp.Text == "")
            {
                txtApp.Text = "Apellido Paterno";
                txtApp.ForeColor = Color.White;

            }
        }

        private void txtApm_Enter(object sender, EventArgs e)
        {
            if (txtApm.Text == "Apellido Materno")
            {
                txtApm.Text = "";
                txtApm.ForeColor = Color.White;

            }
        }

        private void txtApm_Leave(object sender, EventArgs e)
        {
            if (txtApm.Text == "")
            {
                txtApm.Text = "Apellido Materno";
                txtApm.ForeColor = Color.White;

            }
        }

        private void txtCi_Enter(object sender, EventArgs e)
        {
            if (txtCi.Text == "CI")
            {
                txtCi.Text = "";
                txtCi.ForeColor = Color.White;

            }
        }

        private void txtCi_Leave(object sender, EventArgs e)
        {
            if (txtCi.Text == "")
            {
                txtCi.Text = "CI";
                txtCi.ForeColor = Color.White;

            }
        }

        private void txttelefono_Enter(object sender, EventArgs e)
        {
            if (txttelefono.Text == "Telefono")
            {
                txttelefono.Text = "";
                txttelefono.ForeColor = Color.White;

            }
        }

        private void txttelefono_Leave(object sender, EventArgs e)
        {
            if (txttelefono.Text == "")
            {
                txttelefono.Text = "Telefono";
                txttelefono.ForeColor = Color.White;

            }
        }

        private void txtcor_Enter(object sender, EventArgs e)
        {
            if (txtcor.Text == "Correo")
            {
                txtcor.Text = "";
                txtcor.ForeColor = Color.White;

            }
        }

        private void txtcor_Leave(object sender, EventArgs e)
        {
            if (txtcor.Text == "")
            {
                txtcor.Text = "Correo";
                txtcor.ForeColor = Color.White;

            }
        }

        private void txtdire_Enter(object sender, EventArgs e)
        {
            if (txtdire.Text == "Dirección")
            {
                txtdire.Text = "";
                txtdire.ForeColor = Color.White;

            }
        }

        private void txtdire_Leave(object sender, EventArgs e)
        {
            if (txtdire.Text == "")
            {
                txtdire.Text = "Dirección";
                txtdire.ForeColor = Color.White;

            }
        }

        private void txtlog_Enter(object sender, EventArgs e)
        {
            if (txtlog.Text == "Login")
            {
                txtlog.Text = "";
                txtlog.ForeColor = Color.White;

            }
        }

        private void txtlog_Leave(object sender, EventArgs e)
        {
            if (txtlog.Text == "")
            {
                txtlog.Text = "Login";
                txtlog.ForeColor = Color.White;

            }
        }

        private void txtlog_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar >= 33 && e.KeyChar <= 47) || (e.KeyChar >= 58 && e.KeyChar <= 64) || (e.KeyChar >= 91 && e.KeyChar <= 255))
            {
                MessageBox.Show("Solo n<umeros y letras mayusculas", "Alerta", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                e.Handled = true;
                return;
            }
        }

        private void txtNom_TextChanged(object sender, EventArgs e)
        {
            txtNom.Text = System.Globalization.CultureInfo.CurrentCulture.TextInfo.ToTitleCase(txtNom.Text);
            txtNom.SelectionStart = txtNom.Text.Length;
        }

        private void txtApp_TextChanged(object sender, EventArgs e)
        {
            txtApp.Text = System.Globalization.CultureInfo.CurrentCulture.TextInfo.ToTitleCase(txtApp.Text);
            txtApp.SelectionStart = txtApp.Text.Length;
        }

        private void txtApm_TextChanged(object sender, EventArgs e)
        {
            txtApm.Text = System.Globalization.CultureInfo.CurrentCulture.TextInfo.ToTitleCase(txtApm.Text);
            txtApm.SelectionStart = txtApm.Text.Length;
        }

        private void txtdire_TextChanged(object sender, EventArgs e)
        {
            txtdire.Text = System.Globalization.CultureInfo.CurrentCulture.TextInfo.ToTitleCase(txtdire.Text);
            txtdire.SelectionStart = txtdire.Text.Length;
        }
    }
}