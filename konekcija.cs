using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace es_dnevnik_jovan_jovanovic
{
    internal class konekcija
    {
        static public SqlConnection povezi()
        {
            string CS = "Data Source=.\\SQLEXPRESS; Initial Catalog=ednevnik;Integrated Security=True";
            SqlConnection veza = new SqlConnection(CS);
            return veza;
        }
        

    }
}
