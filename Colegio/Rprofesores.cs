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
using System.Security.Cryptography;
using Colegio.CAPADATOS3;

namespace Colegio
{
    public partial class Rprofesores : Form
    {
        public Rprofesores()
        {
            InitializeComponent();
        }
       
        private void AbrirFormInPanel(object Formhijo)
        {
            if (this.panel1.Controls.Count > 0)
                this.panel1.Controls.RemoveAt(0);
            Form fh = Formhijo as Form;
            fh.TopLevel = false;
            fh.Dock = DockStyle.Fill;
            this.panel1.Controls.Add(fh);
            this.panel1.Tag = fh;
            fh.Show();
        }
        private void button2_Click_1(object sender, EventArgs e)
        {
            //CODIGO PARA MOSTRAR EN DATAGRIDVIEW
            pictureBox2.Visible = false;
            SqlConnection con = BDComun.ObtenerConexion();
            if (this.textBox1.Text == "" || this.textBox1.Text == "CI")
            {
                try
                {
                    SqlCommand comando = new SqlCommand("select Nom_usu as 'NOMBRE',App_usu as 'APELLIDO PATERNO',Apm_usu AS 'APELLIDO MATERNO',Ci_usu AS 'CARNET',depto_usu AS 'DEPARTAMENTO',Fecha_nacimiento AS 'FECHA NACIMIENTO',Fecha_ingreso as 'FECHA INGRESO',Genero_usu AS 'GENERO',Direccion_usu as 'DIRECCIÓN',Correo_usu as 'CORREO',telefono AS 'TELEFONO', Nom_cargo AS 'CARGO'  from Usuarios as u, Cargo as c  where u.Id_cargo=c.Id_cargo and u.Estado_usu >=1 and u.Id_cargo = 2", con);
                    SqlDataAdapter adaptador = new SqlDataAdapter();
                    adaptador.SelectCommand = comando;
                    DataTable tabla = new DataTable();
                    adaptador.Fill(tabla);
                    gvUsuarios.DataSource = tabla;
                }
                catch (Exception)
                {
                    MessageBox.Show("NO SE PUDO ENCONTRAR");
                }

            }
            else
            {
                try
                {
                    SqlCommand comando = new SqlCommand("select Nom_usu as 'NOMBRE',App_usu as 'APELLIDO PATERNO',Apm_usu AS 'APELLIDO MATERNO',Ci_usu AS 'CARNET',depto_usu AS 'DEPARTAMENTO',Fecha_nacimiento AS 'FECHA NACIMIENTO',Fecha_ingreso as 'FECHA INGRESO',Genero_usu AS 'GENERO',Direccion_usu as 'DIRECCIÓN',Correo_usu as 'CORREO',telefono AS 'TELEFONO', Nom_cargo AS 'CARGO'  from Usuarios as u, Cargo as c  where Ci_usu = @Ci_usu and u.Id_cargo=c.Id_cargo and u.Estado_usu >=1 and u.Id_cargo = 2", con);
                    comando.Parameters.AddWithValue("@Ci_usu", textBox1.Text);
                    SqlDataAdapter adaptador = new SqlDataAdapter();
                    adaptador.SelectCommand = comando;
                    DataTable tabla = new DataTable();
                    adaptador.Fill(tabla);
                    gvUsuarios.DataSource = tabla;
                }
                catch
                {
                    MessageBox.Show("NO SE PUDO ENCONTRAR");
                }
            }
        }

        private void bttInsert_Click_1(object sender, EventArgs e)
        {
            label1.Visible = false;
            pictureBox2.Visible = false;
            button2.Visible = false;
            button3.Visible = false;
            button5.Visible = false;
            bttInsert.Visible = false;
            gvUsuarios.Visible = false;
            textBox1.Visible = false;
            AbrirFormInPanel(new Añadir_prof());
        }

        private void button3_Click(object sender, EventArgs e)
        {
            label1.Visible = false;
            pictureBox2.Visible = false;
            button2.Visible = false;
            button3.Visible = false;
            button5.Visible = false;
            bttInsert.Visible = false;
            gvUsuarios.Visible = false;
            textBox1.Visible = false;
            AbrirFormInPanel(new Modificar_prof());
        }

        private void button5_Click(object sender, EventArgs e)
        {
            label1.Visible = false;
            pictureBox2.Visible = false;
            button2.Visible = false;
            button3.Visible = false;
            button5.Visible = false;
            bttInsert.Visible = false;
            gvUsuarios.Visible = false;
            textBox1.Visible = false;
            AbrirFormInPanel(new Eliminar_prof());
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

