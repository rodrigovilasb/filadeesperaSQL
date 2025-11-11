using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace filadeesperaSQL
{
    internal class Paciente
    {
        Conexao conexao = new Conexao();
        public int Id { get; set; }
        public string Nome { get; set; }
        public int Idade { get; set; }
        public bool Preferencial { get; set; }

        public void AdicionarPaciente()
        {
            Console.Write("Nome do paciente: ");
            Nome = Console.ReadLine();

            Console.Write("Idade: ");
            Idade = int.Parse(Console.ReadLine());

            Console.Write("É preferencial (s/n)? ");
            Preferencial = Console.ReadLine().ToLower() == "s";
       
            Console.WriteLine($"Nome: {Nome} | Idade: {Idade} | Preferencial: {Preferencial}\n");

            using (MySqlConnection conn = conexao.conectar())
            {
                string sql = "INSERT INTO pacientes (nome, idade, preferencial) VALUES (@n, @i, @p)";
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@n", Nome);
                cmd.Parameters.AddWithValue("@i", Idade);
                cmd.Parameters.AddWithValue("@p", Preferencial);
                cmd.ExecuteNonQuery();
            }
        }


        public void ListarPacientes()
        {

            using (MySqlConnection conn = conexao.conectar())
            {
                string sql = "SELECT * FROM pacientes ORDER BY preferencial DESC, horario ASC";
                MySqlCommand cmd = new MySqlCommand(sql, conn);

                using (MySqlDataReader dr = cmd.ExecuteReader())
                {
                    if (!dr.HasRows)
                    {
                        Console.WriteLine("Nenhum paciente na fila.");
                        return;
                    }

                    Console.WriteLine("\nLISTA DE PACIENTES NA FILA:");
                    int posicao = 1;

                    while (dr.Read())
                    {
                        Console.WriteLine($"{posicao}º - ID {dr["id"]}: {dr["nome"]} | Idade: {dr["idade"]} | Preferencial: {dr["preferencial"]}");
                        posicao++;
                    }
                }
            }
        }

        public void AlterarPaciente()
        {
            ListarPacientes();
            using (MySqlConnection conn = conexao.conectar())
            {
                Console.WriteLine("Digite o ID do paciente a ser alterado:");
                int novoId = int.Parse(Console.ReadLine());
                

                Console.WriteLine("Digite o novo nome:");
                string novoNome = Console.ReadLine();
                Console.WriteLine("Digite a nova idade:");
                int novaIdade = int.Parse(Console.ReadLine());
                Console.WriteLine("É preferencial (s/n)?");
                bool novaPreferencial = Console.ReadLine().ToLower() == "s";

                using  (MySqlConnection conn1 = conexao.conectar())
                {
                    string sql = "UPDATE pacientes SET nome = @n, idade = @i, preferencial = @p WHERE id = @id";
                    MySqlCommand cmd = new MySqlCommand(sql, conn1);
                    cmd.Parameters.AddWithValue("@n", novoNome);
                    cmd.Parameters.AddWithValue("@i", novaIdade);
                    cmd.Parameters.AddWithValue("@p", novaPreferencial);
                    cmd.Parameters.AddWithValue("@id", novoId);
                    cmd.ExecuteNonQuery();

                    if (cmd.ExecuteNonQuery() > 0)
                        Console.WriteLine("Paciente atualizado com sucesso!\n");
                    else
                        Console.WriteLine("Paciente não encontrado!\n");
                }
            
            }
        }

        public void AtenderPaciente()
        {
            using (MySqlConnection conn = conexao.conectar())
            {
                string sql = "SELECT * FROM pacientes ORDER BY preferencial DESC, horario ASC LIMIT 1";
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                using (MySqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        Console.WriteLine($"Atendendo paciente: {dr["nome"]} | Idade: {dr["idade"]} | Preferencial: {dr["preferencial"]}\n");
                        dr.Close();
                        string deleteSql = "DELETE FROM pacientes WHERE id = @id";
                        MySqlCommand deleteCmd = new MySqlCommand(deleteSql, conn);
                        deleteCmd.Parameters.AddWithValue("@id", dr["id"]);
                        deleteCmd.ExecuteNonQuery();
                    }
                    else
                    {
                        Console.WriteLine("Nenhum paciente na fila para atender.\n");
                    }
                 

                }
                
            }
        }
    }
}
