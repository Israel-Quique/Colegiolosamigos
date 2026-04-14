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
    public partial class Eliminados : Form
    {
        public Eliminados()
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
        private void button2_Click(object sender, EventArgs e)
        {
            //MOSTAR EN DATAGRIDVIEW
            pictureBox1.Visible = false;

            SqlConnection con = BDComun.ObtenerConexion();
            SqlCommand comando = new SqlCommand("select Nom_usu as 'NOMBRE',App_usu as 'APELLIDO PATERNO',Apm_usu AS 'APELLIDO MATERNO',Ci_usu AS 'CARNET',depto_usu AS 'DEPARTAMENTO',Fecha_nacimiento AS 'FECHA NACIMIENTO',Fecha_ingreso as 'FECHA INGRESO',Genero_usu AS 'GENERO',Direccion_usu as 'DIRECCIÓN',Correo_usu as 'CORREO',telefono AS 'TELEFONO', Nom_cargo AS 'CARGO'  from Usuarios as u, Cargo as c  where u.Id_cargo=c.Id_cargo and u.Estado_usu = 0", con);
            SqlDataAdapter adaptador = new SqlDataAdapter();
            adaptador.SelectCommand = comando;
            DataTable tabla = new DataTable();
            adaptador.Fill(tabla);
            gvUsuarios.DataSource = tabla;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //MOSTAR EN DATAGRIDVIEW
            pictureBox1.Visible = false;
            SqlConnection con = BDComun.ObtenerConexion();
            SqlCommand comando = new SqlCommand("select Nombre_est as 'NOMBRE',App_est as 'APELLIDO PATERNO',Apm_est AS 'APELLIDO MATERNO',Ci_est AS 'CARNET',Depto_est AS 'DEPARTAMENTO',Fecha_nacimiento AS 'FECHA NACIMIENTO',Genero_est AS 'GENERO',telefono AS 'TELEFONO',Direccion_est AS 'DIRECCION', Nom_grado AS 'GRADO' from Estudiante as u, Grado as c where u.Id_grado=c.Id_grado and u.Estado_est = 0", con);
            SqlDataAdapter adaptador = new SqlDataAdapter();
            adaptador.SelectCommand = comando;
            DataTable tabla = new DataTable();
            adaptador.Fill(tabla);
            gvUsuarios.DataSource = tabla;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            //OCULTAR CAJAS DE TEXTO
            gvUsuarios.Visible = false;
            button1.Visible = false;
            button2.Visible = false;
            button3.Visible = false;
            button5.Visible = false;
            gvUsuarios.Visible = false;

            AbrirFormInPanel(new A_est());
        }

        private void button3_Click(object sender, EventArgs e)
        {
            //CODIGO PARA OCULTAR CAJAS DE TEXTO
            gvUsuarios.Visible = false;
            button1.Visible = false;
            button2.Visible = false;
            button3.Visible = false;
            button5.Visible = false;
            gvUsuarios.Visible = false;
            AbrirFormInPanel(new A_prof());
        }
    }
}
