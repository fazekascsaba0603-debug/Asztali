using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Npgsql;

namespace Mit_fozzek
{
    public static class Database
    {
        public static string ConnectionString =
            "Host=192.168.0.241;Port=5432;Database=mitfozzek;Username=postgres;Password=admin123";
    }
}