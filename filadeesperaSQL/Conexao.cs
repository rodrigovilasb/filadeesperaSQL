using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace filadeesperaSQL
{
    internal class Conexao
    {
        private string stringdeconexao = "server=localhost;database=filadeespera;uid=root;password='';";

        public MySqlConnection conectar()
        {
            MySqlConnection conexao = new MySqlConnection(stringdeconexao);
            conexao.Open();
            return conexao;
        }
    }
}
