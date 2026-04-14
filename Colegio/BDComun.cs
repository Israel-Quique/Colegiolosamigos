using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace Colegio
{
    class BDComun
    {
        public static SqlConnection ObtenerConexion()
        {
            SqlConnection con = new SqlConnection("Data Source = DESKTOP-N0GGLCV\\SQLEXPRESS01; Initial Catalog = U_E_Los_Amigos; Integrated Security = True");
            con.Open();
            return con;
        }
    }
}
