using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Data.SqlClient;

namespace TiendaApp.Data
{
    public class DbContext
    {
        private static DbContext _instance;

        private readonly string _connStr =
    "Server=DESKTOP-QMEIPIV\\SQLEXPRESS;Database=TiendaDb;Trusted_Connection=True;";

        private DbContext() { }

        public static DbContext Instance
        {
            get
            {
                if (_instance == null)
                    _instance = new DbContext();

                return _instance;
            }
        }

        public SqlConnection GetConnection()
        {
            return new SqlConnection(_connStr);
        }
    }
}