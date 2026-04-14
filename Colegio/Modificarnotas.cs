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
    public partial class Modificarnotas : Form
    {
        public Modificarnotas()
        {
            InitializeComponent();
            cargar_dato();
            cargar_datos();
            cargar_dat();
        }
        //CODIGO PARA LLENAR LSO COMBOBOX
        public void cargar_dato()
        {
            SqlConnection con = BDComun.ObtenerConexion();
            SqlCommand cmd = new SqlCommand("SELECT Id_mate,Nombre_materia FROM Materia", con);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            con.Close();
            DataRow fila = dt.NewRow();
            fila["Nombre_materia"] = "Seleciona su materia";
            dt.Rows.InsertAt(fila, 0);
            comboBox3.ValueMember = "Id_mate";
            comboBox3.DisplayMember = "Nombre_materia";
            comboBox3.DataSource = dt;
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
            comboBox2.ValueMember = "Id_grado";
            comboBox2.DisplayMember = "Nom_grado";
            comboBox2.DataSource = dt;
        }
        public void cargar_dat()
        {
            //LLENAR LOS COMBOBOX
            SqlConnection con = BDComun.ObtenerConexion();
            SqlCommand cmd = new SqlCommand("SELECT Id_tri,Nom_tri FROM Trimestres", con);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            con.Close();
            DataRow fila = dt.NewRow();
            fila["Nom_tri"] = "Seleciona un Trimestre";
            dt.Rows.InsertAt(fila, 0);
            comboBox1.ValueMember = "Id_tri";
            comboBox1.DisplayMember = "Nom_tri";
            comboBox1.DataSource = dt;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox3.Enabled = true;
            button1.Enabled = true;
            SqlConnection con = BDComun.ObtenerConexion();
            //CODIGO PARA BUSCAR DATOS Y LLENAR EN LA CAJA DE TEXTO
            SqlCommand comando = new SqlCommand("SELECT * FROM Estudiante as e, Usuarios as u, DEMNT as d WHERE e.Id_est=d.Id_est and u.Id_usu=d.Id_usu and e.Ci_est=@Ci_est and d.Id_tri = @Id_tri and d.Id_mate = @Id_mate and d.Id_grado = @Id_grado", con);
            comando.Parameters.AddWithValue("@Ci_est", textBox1.Text);
            comando.Parameters.AddWithValue("@Ci_usu", textBox2.Text);
            comando.Parameters.AddWithValue("@Id_demnt", comboBox2.SelectedValue);
            comando.Parameters.AddWithValue("@Id_tri", comboBox1.SelectedValue);
            comando.Parameters.AddWithValue("@Id_mate", comboBox3.SelectedValue);
            comando.Parameters.AddWithValue("@Id_grado", comboBox2.SelectedValue);

            SqlDataReader registro = comando.ExecuteReader();
            if (registro.Read())
            {
                textBox1.Text = registro["Ci_est"].ToString();
                textBox2.Text = registro["Ci_usu"].ToString();
                textBox3.Text = registro["Notas"].ToString();
                comboBox1.SelectedValue = registro["Id_tri"].ToString();
                comboBox2.SelectedValue = registro["Id_grado"].ToString();
                comboBox3.SelectedValue = registro["Id_mate"].ToString();
                textBox4.Text = registro["Id_demnt"].ToString();

            }
            else
            {
                MessageBox.Show("LA NOTA A SIDO MODIFICADA");
            }

            con.Close();
            comboBox1.Enabled = false;
            comboBox2.Enabled = false;
            comboBox3.Enabled = false;
            textBox1.Enabled = false;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            SqlConnection con = BDComun.ObtenerConexion();
            string query = "UPDATE DEMNT SET Notas = @Notas WHERE Id_demnt = @Id_demnt";
            SqlCommand comando = new SqlCommand(query, con);
            comando.Parameters.AddWithValue("@Id_demnt", textBox4.Text);
            comando.Parameters.AddWithValue("@Notas", textBox3.Text);
            comando.ExecuteNonQuery();
            MessageBox.Show("EL ESTUDIANTE A SIDO ELIMINADO");
            con.Close();
        }

        private void Modificarnotas_Load(object sender, EventArgs e)
        {
            textBox2.Enabled = false;
            textBox3.Enabled = false;
    
        }

        private void textBox1_Enter(object sender, EventArgs e)
        {
            if (textBox1.Text == "CI Estudiante")
            {
                textBox1.Text = "";
                textBox1.ForeColor = Color.White;

            }
        }

        private void textBox1_Leave(object sender, EventArgs e)
        {
            if (textBox1.Text == "")
            {
                textBox1.Text = "CI Estudiante";
                textBox1.ForeColor = Color.White;

            }
        }

        private void textBox2_Enter(object sender, EventArgs e)
        {
            if (textBox2.Text == "CI Docente")
            {
                textBox2.Text = "";
                textBox2.ForeColor = Color.White;

            }
        }

        private void textBox2_Leave(object sender, EventArgs e)
        {
            if (textBox2.Text == "")
            {
                textBox2.Text = "CI Docente";
                textBox2.ForeColor = Color.White;

            }
        }

        private void textBox3_Enter(object sender, EventArgs e)
        {
            if (textBox3.Text == "Nota")
            {
                textBox3.Text = "";
                textBox3.ForeColor = Color.White;

            }
        }

        private void textBox3_Leave(object sender, EventArgs e)
        {
            if (textBox3.Text == "")
            {
                textBox3.Text = "Nota";
                textBox3.ForeColor = Color.White;

            }
        }

        private void textBox3_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar >= 33 && e.KeyChar <= 47) || (e.KeyChar >= 58 && e.KeyChar <= 255))
            {
                MessageBox.Show("Solo números", "Alerta", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                e.Handled = true;
                return;
            }
        }

        private void textBox2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar >= 33 && e.KeyChar <= 47) || (e.KeyChar >= 58 && e.KeyChar <= 255))
            {
                MessageBox.Show("Solo números", "Alerta", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                e.Handled = true;
                return;
            }
        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar >= 33 && e.KeyChar <= 47) || (e.KeyChar >= 58 && e.KeyChar <= 255))
            {
                MessageBox.Show("Solo números", "Alerta", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                e.Handled = true;
                return;
            }
        }
    }
}


