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
    public partial class Modificar_prof : Form
    {
        public Modificar_prof()
        {
            InitializeComponent();
            cargar_datos();
            cargar_dato();
        }
        //LLENAR LOS COMBOBOX
        public void cargar_datos()
        {
            SqlConnection con = BDComun.ObtenerConexion();
            SqlCommand cmd = new SqlCommand("SELECT Id_cargo,Nom_cargo FROM Cargo WHERE Id_cargo = 2", con);
        SqlDataAdapter da = new SqlDataAdapter(cmd);
        DataTable dt = new DataTable();
        da.Fill(dt);
        con.Close();
        DataRow fila = dt.NewRow();
        fila["Nom_cargo"] = "Seleciona un cargo";
        dt.Rows.InsertAt(fila, 0);
        comboBox1.ValueMember = "Id_cargo";
        comboBox1.DisplayMember = "Nom_cargo";
        comboBox1.DataSource = dt;
        }
        public void cargar_dato()
        {
            //CODIGO PARA LLENAR CAJAS DE TEXTO
            SqlConnection con = BDComun.ObtenerConexion();
            SqlCommand cmd = new SqlCommand("SELECT Id_mate,Nombre_materia FROM Materia", con);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            con.Close();
            DataRow fila = dt.NewRow();
            fila["Nombre_materia"] = "Seleciona su materia";
            dt.Rows.InsertAt(fila, 0);
            comboBox4.ValueMember = "Id_mate";
            comboBox4.DisplayMember = "Nombre_materia";
            comboBox4.DataSource = dt;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //CODIGO PARA MODIFICAR DOCENTE
            SqlConnection con = BDComun.ObtenerConexion();
            try
            {
                string query = "UPDATE Usuarios SET Nom_usu = @Nom_usu , App_usu = @App_usu , Apm_usu = @Apm_usu , Ci_usu = @Ci_usu , Depto_usu = @Depto_usu , Fecha_nacimiento = @Fecha_nacimiento , Fecha_ingreso = @Fecha_ingreso , Genero_usu = @Genero_usu , Direccion_usu = @Direccion_usu , Correo_usu = @Correo_usu , telefono = @telefono , Login_usu = @Login_usu , Paswword = @Password_usu , Id_cargo = @Id_cargo , Id_mate = @Id_mate WHERE Id_usu = @Id_usu";
               
                SqlCommand comando = new SqlCommand(query, con);


                comando.Parameters.AddWithValue("@Nom_usu", txtNom.Text);
                comando.Parameters.AddWithValue("@App_usu", txtApp.Text);
                comando.Parameters.AddWithValue("@Apm_usu", txtApm.Text);
                comando.Parameters.AddWithValue("@Ci_usu", txtCi.Text);
                comando.Parameters.AddWithValue("@Depto_usu", comboBox3.Text);
                comando.Parameters.AddWithValue("@Fecha_nacimiento", Convert.ToDateTime(dateTimePicker1.Text));
                comando.Parameters.AddWithValue("@Fecha_ingreso", Convert.ToDateTime(dateTimePicker2.Text));
                comando.Parameters.AddWithValue("@Genero_usu", comboBox2.Text);
                comando.Parameters.AddWithValue("@telefono", txttelefono.Text);
                comando.Parameters.AddWithValue("@Direccion_usu", txtdire.Text);
                comando.Parameters.AddWithValue("@Correo_usu", txtcor.Text);
                comando.Parameters.AddWithValue("@Login_usu", txtLogin.Text);
                comando.Parameters.AddWithValue("@Password_usu", txtPassword.Text);
                comando.Parameters.AddWithValue("@Id_cargo", comboBox1.SelectedValue);
                comando.Parameters.AddWithValue("@Id_usu", textBox1.Text);
                comando.Parameters.AddWithValue("@Id_mate", comboBox4.SelectedValue);
                comando.ExecuteNonQuery();
                MessageBox.Show("EL PROFESOR " + " " + txtNom.Text.ToUpper() + " " + txtApp.Text.ToUpper() + " " + "A SIDO MODIFICADO");
                con.Close();

            }
            catch
            {
                MessageBox.Show("");
            }
        }

        private void BUSCAR_Click(object sender, EventArgs e)
        {

            SqlConnection con = BDComun.ObtenerConexion();
            //CODIGO PARA BUSCAR
            SqlCommand comando = new SqlCommand("SELECT * FROM Usuarios WHERE Ci_usu = @Ci_usu and Id_mate >= 1", con);
            comando.Parameters.AddWithValue("@Ci_usu", txtCi.Text);
       
            SqlDataReader registro = comando.ExecuteReader();
            if (registro.Read())
            {
                textBox1.Text = registro["Id_usu"].ToString();
                txtNom.Text = registro["Nom_usu"].ToString();
                txtApp.Text = registro["App_usu"].ToString();
                txtApm.Text = registro["Apm_usu"].ToString();
                txtCi.Text = registro["Ci_usu"].ToString();
                comboBox3.Text = registro["Depto_usu"].ToString();
                dateTimePicker1.Text = registro["Fecha_nacimiento"].ToString();
                dateTimePicker2.Text = registro["Fecha_ingreso"].ToString();
                comboBox2.Text = registro["Genero_usu"].ToString();
                txttelefono.Text = registro["telefono"].ToString();
                txtdire.Text = registro["Direccion_usu"].ToString();
                txtcor.Text = registro["Correo_usu"].ToString();
                txtLogin.Text = registro["Login_usu"].ToString();
                txtPassword.Text = registro["Paswword"].ToString();
                comboBox1.SelectedValue = registro["Id_cargo"].ToString();
                comboBox4.SelectedValue = registro["Id_mate"].ToString();
                //CODIGO PARA REACTIVAR 
                label17.Visible = false;
                pictureBox2.Visible = false;
                txtApm.Enabled = true;
                txtNom.Enabled = true;
                txtApp.Enabled = true;
                txtPassword.UseSystemPasswordChar = true;
                dateTimePicker1.Enabled = true;
                dateTimePicker2.Enabled = true;

                txttelefono.Enabled = true;
                txtdire.Enabled = true;
                txtcor.Enabled = true;
                txtPassword.Enabled = true;
                comboBox1.Enabled = true;
                comboBox2.Enabled = true;
                comboBox3.Enabled = true;
                comboBox4.Enabled = true;
            }
            else
            {
                MessageBox.Show("EL PROFESOR CON CARNET "+ txtCi.Text +" NO SE PUDO ENCONTRAR");

            }
            con.Close();
        }
        private void Modificar_prof_Load(object sender, EventArgs e)
        {
            label17.Text = "POR FAVOR INGRESE SU CARNET";

            txtApm.Enabled = false;
            txtNom.Enabled = false;
            txtApp.Enabled = false;

            dateTimePicker1.Enabled = false;
            dateTimePicker2.Enabled = false;

            txttelefono.Enabled = false;
            txtdire.Enabled = false;
            txtcor.Enabled = false;
            txtLogin.Enabled = false;
            txtPassword.Enabled = false;
            comboBox1.Enabled = false;
            comboBox2.Enabled = false;
            comboBox3.Enabled = false;
            comboBox4.Enabled = false;
        }
        //VALIDACIONES
        private void label16_Click(object sender, EventArgs e)
        {

        }

        private void txtPassword_Enter(object sender, EventArgs e)
        {
            if (txtPassword.Text == "PASSWORD")
            {
                txtPassword.Text = "";
                txtPassword.ForeColor = Color.DimGray;
                txtPassword.UseSystemPasswordChar = true;
            }
        }

        private void txtPassword_Leave(object sender, EventArgs e)
        {
            if (txtPassword.Text == "")
            {
                txtPassword.Text = "PASSWORD";
                txtPassword.ForeColor = Color.DimGray;
                txtPassword.UseSystemPasswordChar = false;
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            if (txtPassword.UseSystemPasswordChar == false)
            {
                txtPassword.UseSystemPasswordChar = true;
            }
            else
            {
                txtPassword.UseSystemPasswordChar = false;
            }
        }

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

        private void txtdire_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar >= 33 && e.KeyChar <= 64) || (e.KeyChar >= 91 && e.KeyChar <= 96) || (e.KeyChar >= 123 && e.KeyChar <= 255))
            {
                MessageBox.Show("Solo Letras", "Alerta", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                e.Handled = true;
                return;
            }
        }

        private void txtLogin_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar >= 33 && e.KeyChar <= 47) || (e.KeyChar >= 58 && e.KeyChar <= 64) || (e.KeyChar >= 91 && e.KeyChar <= 255))
            {
                MessageBox.Show("Solo n<umeros y letras mayusculas", "Alerta", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                e.Handled = true;
                return;
            }
        }

        private void txtPassword_KeyPress(object sender, KeyPressEventArgs e)
        {

            if ((e.KeyChar >= 33 && e.KeyChar <= 46) || (e.KeyChar >= 91 && e.KeyChar <= 96) || (e.KeyChar >= 123 && e.KeyChar <= 255))
            {
                MessageBox.Show("Error", "Alerta", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                e.Handled = true;
                return;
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
            if ((e.KeyChar >= 33 && e.KeyChar <= 46) || (e.KeyChar >= 91 && e.KeyChar <= 96) || (e.KeyChar >= 123 && e.KeyChar <= 255))
            {
                MessageBox.Show("Error", "Alerta", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                e.Handled = true;
                return;
            }
        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {
           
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

        private void txtdire_Enter(object sender, EventArgs e)
        {
            if (txtdire.Text == "dirección")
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

        private void txtLogin_Enter(object sender, EventArgs e)
        {
            if (txtLogin.Text == "Login")
            {
                txtLogin.Text = "";
                txtLogin.ForeColor = Color.White;

            }
        }

        private void txtLogin_Leave(object sender, EventArgs e)
        {
            if (txtLogin.Text == "")
            {
                txtLogin.Text = "Login";
                txtLogin.ForeColor = Color.White;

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
            if (txttelefono.Text == "Telefono")
            {
                txttelefono.Text = "";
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

        private void txtCi_TextChanged(object sender, EventArgs e)
        {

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
