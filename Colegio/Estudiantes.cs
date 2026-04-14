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
    public partial class Estudiantes : Form
    {
        
        public Estudiantes()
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
        private void button3_Click(object sender, EventArgs e)
        {
            label1.Visible = false;
            pictureBox2.Visible = false;
            button2.Visible = false;
            button3.Visible = false;
            button4.Visible = false;
            button6.Visible = false;
            textBox1.Visible = false;
            dataGridView1.Visible = false;
            AbrirFormInPanel(new Agregar_est());

        }

        private void button2_Click(object sender, EventArgs e)
        {
            //CODIGO PARA MOSTRAR EN EL DATAGRIDVIEW
            pictureBox2.Visible = false;
            SqlConnection con = BDComun.ObtenerConexion();
            if (this.textBox1.Text == "" || this.textBox1.Text=="CI")
            {
                try
                {
                    SqlCommand comando = new SqlCommand("select Nombre_est as 'NOMBRE',App_est as 'APELLIDO PATERNO',Apm_est AS 'APELLIDO MATERNO',Ci_est AS 'CARNET',Depto_est AS 'DEPARTAMENTO',Fecha_nacimiento AS 'FECHA NACIMIENTO',Genero_est AS 'GENERO',telefono AS 'TELEFONO',Direccion_est AS 'DIRECCION', Nom_grado AS 'GRADO' from Estudiante as u, Grado as c where u.Id_grado=c.Id_grado and u.Estado_est >=1", con);
                    SqlDataAdapter adaptador = new SqlDataAdapter();
                    adaptador.SelectCommand = comando;
                    DataTable tabla = new DataTable();
                    adaptador.Fill(tabla);
                    dataGridView1.DataSource = tabla;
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
                    SqlCommand comando = new SqlCommand("select Nombre_est as 'NOMBRE',App_est as 'APELLIDO PATERNO',Apm_est AS 'APELLIDO MATERNO',Ci_est AS 'CARNET',Depto_est AS 'DEPARTAMENTO',Fecha_nacimiento AS 'FECHA NACIMIENTO',Genero_est AS 'GENERO',telefono AS 'TELEFONO',Direccion_est AS 'DIRECCION', Nom_grado AS 'GRADO' from Estudiante as u, Grado as c where Ci_est = @Ci_est and u.Id_grado=c.Id_grado and u.Estado_est >=1", con);
                    comando.Parameters.AddWithValue("@Ci_est", textBox1.Text);
                    SqlDataAdapter adaptador = new SqlDataAdapter();
                    adaptador.SelectCommand = comando;
                    DataTable tabla = new DataTable();
                    adaptador.Fill(tabla);
                    dataGridView1.DataSource = tabla;
                }
                catch
                {
                    MessageBox.Show("NO SE PUDO ENCONTRAR");
                }
            }
        }
        private void button4_Click(object sender, EventArgs e)
        {
            label1.Visible = false;
            pictureBox2.Visible = false;
            button2.Visible = false;
            button3.Visible = false;
            button4.Visible = false;
            button6.Visible = false;
            textBox1.Visible = false;
            dataGridView1.Visible = false;
            AbrirFormInPanel(new Modificar_est());
        }

        private void button6_Click(object sender, EventArgs e)
        {
            label1.Visible = false;
            pictureBox2.Visible = false;
            button2.Visible = false;
            button3.Visible = false;
            button4.Visible = false;
            button6.Visible = false;
            textBox1.Visible = false;
            dataGridView1.Visible = false;
            AbrirFormInPanel(new Eliminar_est());
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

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
