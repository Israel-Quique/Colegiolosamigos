using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Colegio.CAPADATOS2;
using System.Data.SqlClient;

namespace Colegio
{
    public partial class Notas : Form
    {
        

        Class_notas objnotas = new Class_notas();
        public Notas()
        {
            InitializeComponent();
        }

        private void Notas_Load(object sender, EventArgs e)
        {
            ListarTrimestres();
            ListarGrado();
            ListarMateria();

        }
        //LLENAR CAJAS DE LOS COMBOBX
        private void ListarTrimestres()
        {
            Class_notas objtri = new Class_notas();
            CbxTrimestre.DataSource = objtri.ListarTrimestre();
            CbxTrimestre.DisplayMember = "Nom_tri";
            CbxTrimestre.ValueMember = "Id_tri";
        }
        private void ListarGrado()
        {
            Class_notas objgrad = new Class_notas();
            CbxCurso.DataSource = objgrad.ListarGrado();
            CbxCurso.DisplayMember = "Nom_grado";
            CbxCurso.ValueMember = "Id_grado";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //CODIGO PARA MOSTRAR ESTUDIANTES
            this.TxtCodigoAlumno.Visible = true;
            this.TxtNota.Visible = true;
            this.Label5.Visible = true;
            this.Label2.Visible = true;
            this.txt_ci_doc.Visible = true;
            this.label3.Visible = true;
            SqlConnection con = BDComun.ObtenerConexion();
            SqlCommand comando = new SqlCommand("select Nombre_est as 'NOMBRE',App_est as 'APELLIDO PATERNO',Apm_est as 'APELLIDO MATERNO',Ci_est as 'CARNET',Depto_est as 'CIUDAD',telefono as 'TELEFONO',Nom_grado as 'GRADO' from Estudiante as u, Grado as c where u.Estado_est = 1 and u.Id_grado=c.Id_grado and u.Id_grado = @Id_grado", con);
            comando.Parameters.AddWithValue("@Id_grado", CbxCurso.SelectedValue);
            
            SqlDataAdapter adaptador = new SqlDataAdapter();
            adaptador.SelectCommand = comando;
            DataTable tabla = new DataTable();
            adaptador.Fill(tabla);
            dataGridView1.DataSource = tabla;
            con.Close();

        }
        //LLENAR LOS COMBOBOX
        private void ListarMateria()
        {
            Class_notas objgrad = new Class_notas();
            cbxMateria.DataSource = objgrad.ListarMateria();
            cbxMateria.DisplayMember = "Nombre_materia";
            cbxMateria.ValueMember = "Id_mate";
        }
        //CODIGO PARA AGREGAR NOTAS
        private void button2_Click(object sender, EventArgs e)
        {
            SqlConnection con = BDComun.ObtenerConexion();
            string query = "select e.Ci_est , u.Ci_usu ,d.Id_tri, d.Id_mate,d.Id_grado from DEMNT as d , Estudiante as e , Usuarios as u , Trimestres as t, Materia as m , Grado as g where e.Ci_est = @Ci_est and u.Ci_usu=@Ci_usu and d.Id_tri=@Id_tri and d.Id_mate = @Id_mate and d.Id_grado = @Id_grado ";
            SqlCommand comando = new SqlCommand(query, con);
            comando.Parameters.AddWithValue("@Ci_est", TxtCodigoAlumno.Text);
            comando.Parameters.AddWithValue("@CI_usu", txt_ci_doc.Text);
            comando.Parameters.AddWithValue("@Id_tri", CbxTrimestre.SelectedValue);
            comando.Parameters.AddWithValue("@Id_mate", cbxMateria.SelectedValue);
            comando.Parameters.AddWithValue("@Id_grado", CbxCurso.SelectedValue);
            SqlDataReader registro = comando.ExecuteReader();
            if(registro.Read())
            {
                MessageBox.Show(" YA HAY UNA NOTA CON EL MISMO TRIMESTRE MATERIA Y ESTUDIANTE");
                con.Close();
            }
            else 
            {
                registro.Close();
                comando.ExecuteNonQuery();
                SqlCommand coman = new SqlCommand("SELECT e.Id_est,e.Ci_est,u.Id_usu,u.Ci_usu FROM Estudiante as e, Usuarios as u WHERE e.Ci_est = @Ci_est and u.Ci_usu = @Ci_usu and u.Id_mate = @Id_mate", con);
                coman.Parameters.AddWithValue("@Ci_est", TxtCodigoAlumno.Text);
                coman.Parameters.AddWithValue("@Ci_usu", txt_ci_doc.Text);
                coman.Parameters.AddWithValue("@Id_mate", cbxMateria.SelectedValue);
                SqlDataReader regi = coman.ExecuteReader();
                if (regi.Read())
                {
                        TxtCodigoAlumno.Text = regi["Id_est"].ToString();
                        txt_ci_doc.Text = regi["Id_usu"].ToString();
                        objnotas.InsertarNotas(Convert.ToInt32(TxtCodigoAlumno.Text), Convert.ToInt32(txt_ci_doc.Text), Convert.ToInt32(CbxTrimestre.SelectedValue), Convert.ToInt32(cbxMateria.SelectedValue), Convert.ToInt32(CbxCurso.SelectedValue), Convert.ToInt32(TxtNota.Text));
                        TxtCodigoAlumno.Text = regi["Ci_est"].ToString();
                        txt_ci_doc.Text = regi["Ci_usu"].ToString();
                        MessageBox.Show("Se inserto correctamente");
                        TxtNota.Text = "";   
                }
                con.Close();
            }
            con.Close();
           
        }
        //VALIDACIONES 
        private void TxtCodigoAlumno_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar >= 33 && e.KeyChar <= 47) || (e.KeyChar >= 58 && e.KeyChar <= 255))
            {
                MessageBox.Show("Solo se permiten números", "Alerta", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                e.Handled = true;
                return;
            }
        }

        private void txt_ci_doc_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar >= 33 && e.KeyChar <= 47) || (e.KeyChar >= 58 && e.KeyChar <= 255))
            {
                MessageBox.Show("Solo se permiten números", "Alerta", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                e.Handled = true;
                return;
            }
        }

        private void TxtNota_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar >= 33 && e.KeyChar <= 47) || (e.KeyChar >= 58 && e.KeyChar <= 255))
            {
                MessageBox.Show("Solo se permiten números", "Alerta", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                e.Handled = true;
                return;
            }
        }

        private void TxtCodigoAlumno_Enter(object sender, EventArgs e)
        {
            if (TxtCodigoAlumno.Text == "CI. Estudiante")
            {
                TxtCodigoAlumno.Text = "";
                TxtCodigoAlumno.ForeColor = Color.White;

            }
        }

        private void TxtCodigoAlumno_Leave(object sender, EventArgs e)
        {
            if (TxtCodigoAlumno.Text == "")
            {
                TxtCodigoAlumno.Text = "CI. Estudiante";
                TxtCodigoAlumno.ForeColor = Color.White;

            }
        }

        private void txt_ci_doc_Enter(object sender, EventArgs e)
        {
            if (txt_ci_doc.Text == "CI. Profesor")
            {
                txt_ci_doc.Text = "";
                txt_ci_doc.ForeColor = Color.White;

            }
        }

        private void txt_ci_doc_Leave(object sender, EventArgs e)
        {
            if (txt_ci_doc.Text == "")
            {
                txt_ci_doc.Text = "CI. Profesor";
                txt_ci_doc.ForeColor = Color.White;

            }
        }

        private void TxtNota_Enter(object sender, EventArgs e)
        {
            if (TxtNota.Text == "Nota")
            {

                TxtNota.Text = "";
                TxtNota.ForeColor = Color.White;

            }
        }

        private void TxtNota_Leave(object sender, EventArgs e)
        {
            if (TxtNota.Text == "")
            {
            TxtNota.Text = "Nota";
            TxtNota.ForeColor = Color.White;

            }
        }
    }   
}
