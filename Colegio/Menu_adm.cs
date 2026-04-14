using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Data.SqlClient;
using Colegio.CAPADATOS2;
using Colegio.CAPADATOS3;

namespace Colegio
{
    public partial class Menu_adm : Form
    {
       
        public Menu_adm()
        {
            InitializeComponent();
        }
 
        [DllImport("user32.DLL", EntryPoint = "ReleaseCapture")]

        private extern static void ReleaseCaptur();
        [DllImport("user32.DLL", EntryPoint = "SendMessage")]

        private extern static void SendMessage(System.IntPtr hwnd, int wmsg, int wparam, int lparam);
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
        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            if (Sidebar.Width == 270)
            {
                Sidebar.Visible = false;
                Sidebar.Width = 68;
                SidebarWrapper.Width = 68;
                LineaSidebar.Width = 52;
                AnimacionSidebar.Show(Sidebar);
            }
            else
            {
                Sidebar.Visible = false;
                Sidebar.Width = 270;
                SidebarWrapper.Width = 270;
                LineaSidebar.Width = 252;
                AnimacionSidebarBack.Show(Sidebar);
            }
        }

        private void Sidebar_Paint(object sender, PaintEventArgs e)
        {

        }

        private void iconcerrar_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            AbrirFormInPanel(new RAdm());
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            labelHora.Text = DateTime.Now.ToString("hh:mm:ss");
            labelFecha.Text = DateTime.Now.ToLongDateString();
        }

        private void iconmini_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void iconrestaurar_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Normal;
            iconrestaurar.Visible = false;
            iconmax.Visible = true;
        }

        private void iconmax_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            iconrestaurar.Visible = true;
            iconmax.Visible = false;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            AbrirFormInPanel(new Rprofesores());
        }

        private void button5_Click(object sender, EventArgs e)
        {
            
            panel4.Visible = true;
        }

        private void button6_Click(object sender, EventArgs e)
        {
            AbrirFormInPanel(new Eliminados());
        }

        private void button7_Click(object sender, EventArgs e)
        {
            AbrirFormInPanel(new GBoletines());
        }

        private void panelcabezera_Paint(object sender, PaintEventArgs e)
        {
            SqlConnection con = BDComun.ObtenerConexion();
            SqlCommand comando = new SqlCommand("SELECT Nom_usu FROM Usuarios", con);
            SqlDataReader registro = comando.ExecuteReader();
            if (registro.Read())
            {
                lblmensaje.Text = registro["Nom_usu"].ToString();
            }
            con.Close();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            AbrirFormInPanel(new Listas());
        }

        private void button8_Click(object sender, EventArgs e)
        {
            paneldesp.Visible = true;

        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            paneldesp.Visible = false;
        }

        private void button9_Click(object sender, EventArgs e)
        {
            AbrirFormInPanel(new Estudiantes());
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {
            paneldesp.Visible = false;
        }

        private void pictureBox6_Click_1(object sender, EventArgs e)
        {
            panel4.Visible = false;
        }

        private void button10_Click(object sender, EventArgs e)
        {
            AbrirFormInPanel(new Notas());
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            AbrirFormInPanel(new Modificarnotas());
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox7_Click(object sender, EventArgs e)
        {
            this.Close();
            Login abrir = new Login();
            abrir.Show();
            this.Hide();
        }
    }
}

