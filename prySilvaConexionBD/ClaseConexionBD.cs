using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prySilvaConexionBD
{
    internal class ClaseConexionBD
    {
        OleDbConnection connection = new OleDbConnection();
 
        public void ConectarBD() {
            connection = new OleDbConnection();
            connection.ConnectionString = "Provider=Microsoft.Jet.OLEDB.4.0; " +
            "Data Source=\" + Application.StartupPath + \"\\\\baseJuegoRPG.accdb\"";

            connection.Open();
        }





    }
}
