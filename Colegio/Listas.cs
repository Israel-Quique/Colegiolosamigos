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
    public partial class Listas : Form
    {
      
        public Listas()
        {
            InitializeComponent();
            //cargar_datos();
        }
        private void ListarGrado()
        {
            Clase_est objProd = new Clase_est();
            comboBox1.DataSource = objProd.ListarGrado();
            comboBox1.DisplayMember = "Nom_grado";
            comboBox1.ValueMember = "Id_grado";
        }
        private void button1_Click(object sender, EventArgs e)
        {
            pictureBox2.Visible = false;
            SqlConnection con = BDComun.ObtenerConexion();
            SqlCommand comando = new SqlCommand("select Nombre_est as 'NOMBRE',App_est as 'APELLIDO PATERNO',Apm_est as 'APELLIDO MATERNO',Ci_est as 'CARNET',Depto_est as 'CIUDAD',telefono as 'TELEFONO',Nom_grado as 'GRADO' from Estudiante as u, Grado as c where u.Estado_est = 1 and u.Id_grado=c.Id_grado and u.Id_grado = @Id_grado", con);
            comando.Parameters.AddWithValue("@Id_grado", comboBox1.SelectedValue);
            SqlDataAdapter adaptador = new SqlDataAdapter();
            adaptador.SelectCommand = comando;
            DataTable tabla = new DataTable();
            adaptador.Fill(tabla);
            dataGridView1.DataSource = tabla;
            con.Close();
        }
        private void Listas_Load(object sender, EventArgs e)
        {
            ListarGrado();
        }
    }
}
 