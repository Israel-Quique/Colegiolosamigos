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
using System.Linq.Expressions;

namespace Colegio
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        int contador;
        int intentos = 3;
        public void Logear(string usuario, string contrasena)
        {
            SqlConnection con = BDComun.ObtenerConexion();
            try
            {

                //encriptar la contraseña 
                SqlCommand cmd = new SqlCommand("SELECT Nom_usu, Id_cargo FROM Usuarios WHERE Estado_usu >=1 and Login_usu = @Login_usu AND Paswword = @pas", con);
                cmd.Parameters.AddWithValue("Login_usu", usuario);
                cmd.Parameters.AddWithValue("pas", contrasena);

                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();

                sda.Fill(dt);

                if (dt.Rows.Count == 1)
                {
                    this.Hide();

                    if (dt.Rows[0][1].ToString() == "1")
                    {
                        //new Menu_adm(dt.Rows[0][0].ToString()).Show();
                        Menu_adm abrir = new Menu_adm();
                        abrir.Show();
                        this.Hide();
                    }
                    else if (dt.Rows[0][1].ToString() == "2")
                    {

                        //new Menu_pro(dt.Rows[0][0].ToString()).Show();
                        Menu_pro abrir = new Menu_pro();
                        abrir.Show();
                        this.Hide();
                    }
                }
                else
                {
                     lbl2.Text = intentos.ToString();
                    intentos--;
                    lbl2.Text = intentos.ToString();

                    label7.Text="Usuario y/o Contraseña incorrecta";
                    pictureBox5.Visible = true;

                    if (intentos == 0)
                    {
                        MessageBox.Show("Has agotado el número de intentos, por favor,espere 1 minuto y vuelva a intentarlo", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        button2.Enabled = false;
                        txtusua.Enabled = false;
                        txtpassw.Enabled = false;
                        iconocerrar.Enabled = false;
                        label6.Visible = true;
                        label4.Visible = true;
                        lblTiempo.Visible = true;
                        label7.Text = "";
                        pictureBox5.Visible = false;
                        contador = 60;
                        this.lblTiempo.Text = Convert.ToInt32(contador).ToString();
                        this.timer1.Enabled = true;
                        intentos = 3;

                    }
                    con.Close();
                }
            }
            catch (Exception e)
            {
                MessageBox.Show(e.Message);
            }
            finally
            {
                con.Close();

            }
        }
        
        
        private void button2_Click(object sender, EventArgs e)
        {
            Logear(this.txtusua.Text, this.txtpassw.Text);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            
        }

        private void iconminimizar_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void iconocerrar_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void txtusua_Enter(object sender, EventArgs e)
        {
            if (txtusua.Text == "USUARIO")
            {
                txtusua.Text = "";
                txtusua.ForeColor = Color.White;

            }
        }

        private void txtusua_Leave(object sender, EventArgs e)
        {
            if (txtusua.Text == "")
            {
                txtusua.Text = "USUARIO";
                txtusua.ForeColor = Color.White;

            }
        }

        private void txtpassw_Enter(object sender, EventArgs e)
        {
            if (txtpassw.Text == "PASSWORD")
            {
                txtpassw.Text = "";
                txtpassw.ForeColor = Color.White;
                txtpassw.UseSystemPasswordChar = true;
            }
        }

        private void txtpassw_Leave(object sender, EventArgs e)
        {
            if (txtpassw.Text == "")
            {
                txtpassw.Text = "PASSWORD";
                txtpassw.ForeColor = Color.White;
                txtpassw.UseSystemPasswordChar = false;
            }
        }

        private void txtusua_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar >= 33 && e.KeyChar <= 47) || (e.KeyChar >= 58 && e.KeyChar <= 64) || (e.KeyChar >= 91 && e.KeyChar <= 255))
            {
                MessageBox.Show("Solo n<umeros y letras mayusculas", "Alerta", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                e.Handled = true;
                return;
            }
        }

        private void txtpassw_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar >= 123 && e.KeyChar <= 255))
            {
                MessageBox.Show("ERROR", "Alerta", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                e.Handled = true;
                return;
            }
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            if (txtpassw.UseSystemPasswordChar == false)
            {
                txtpassw.UseSystemPasswordChar = true;
            }
            else
            {
                txtpassw.UseSystemPasswordChar = false;
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            contador = contador - 1;
            this.lblTiempo.Text = contador.ToString();
            if (contador == 0) 
            {
                this.timer1.Enabled = false;
                this.txtusua.Enabled = true;
                this.txtpassw.Enabled = true;
                this.iconocerrar.Enabled = true;
                label4.Visible = false;
                label6.Visible = false;
                lblTiempo.Visible = false;
                button2.Enabled = true;
            }
        }
    }
}
