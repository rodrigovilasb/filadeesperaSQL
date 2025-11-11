using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace filadeesperaSQL
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Paciente p = new Paciente();
            Menu m = new Menu();

            m.Exibir();
        }
    }
}
