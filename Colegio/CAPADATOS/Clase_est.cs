using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;

namespace Colegio.CAPADATOS
{
    class Clase_est
    {
        private ConexionBD Conexion = new ConexionBD();
        private SqlCommand Comando = new SqlCommand();
        private SqlDataReader LeerFilas;

        public DataTable ListarGrado()
        {
            DataTable Tabla = new DataTable();
            Comando.Connection = Conexion.AbrirConexion();
            Comando.CommandText = "ListarGrado";
            Comando.CommandType = CommandType.StoredProcedure;
            LeerFilas = Comando.ExecuteReader();
            Tabla.Load(LeerFilas);
            LeerFilas.Close();
            Conexion.CerrarConexion();
            return Tabla;
        }
        public void InsertarEstudiante(string Nombre_est, string App_est, string Apm_est, int Ci_est, 
            string Depto_est, DateTime Fecha_nacimiento, string Genero_est, int telefono, string Direccion_est, 
            int Estado_est, int Id_grado)
        {
            
            Comando.Connection = Conexion.AbrirConexion();
            Comando.CommandText = "AgregarEstudiante";
            Comando.CommandType = CommandType.StoredProcedure;
            Comando.Parameters.AddWithValue("@Nombre_est", Nombre_est);
            Comando.Parameters.AddWithValue("@App_est", App_est);
            Comando.Parameters.AddWithValue("@Apm_est", Apm_est);
            Comando.Parameters.AddWithValue("@Ci_est", Ci_est);
            Comando.Parameters.AddWithValue("@Depto_est", Depto_est);
            Comando.Parameters.AddWithValue("@Fecha_nacimiento", Fecha_nacimiento);
            Comando.Parameters.AddWithValue("@Genero_est", Genero_est);
            Comando.Parameters.AddWithValue("@telefono", telefono);
            Comando.Parameters.AddWithValue("@Direccion_est", Direccion_est);
            Comando.Parameters.AddWithValue("@Estado_est", Estado_est);
            Comando.Parameters.AddWithValue("@Id_grado", Id_grado);
            Comando.ExecuteNonQuery();
            Comando.Parameters.Clear();
            Conexion.CerrarConexion();
        }
        public DataTable ListarEstudiante()
        {
            DataTable Tabla = new DataTable();
            Comando.Connection = Conexion.AbrirConexion();
            Comando.CommandText = "ListarEstudiante";
            Comando.CommandType = CommandType.StoredProcedure;
            LeerFilas = Comando.ExecuteReader();
            Tabla.Load(LeerFilas);
            LeerFilas.Close();
            Conexion.CerrarConexion();
            return Tabla;
           
        }
 
        
    }
}
