using Mysqlx.Connection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace filadeesperaSQL
{
    internal class Menu
    {

        Paciente p = new Paciente();
        public void Exibir()
        {
            bool sair = false;
            while (!sair)
            {
                Console.Clear();
                Console.Title = "Fila de Espera - MySQL";
                Console.WriteLine("Fila de Espera - MySQL\n");
                Console.WriteLine("MENU DE OPÇÕES:\n");
                Console.WriteLine("1 - Adicionar paciente");
                Console.WriteLine("2 - Listar pacientes");
                Console.WriteLine("3 - Alterar paciente");
                Console.WriteLine("4 - Atender paciente");
                Console.WriteLine("q - Sair\n");
                Console.Write("Escolha uma opção: ");
                string opcao = Console.ReadLine();
                switch (opcao)
                {
                    case "1":
                        p.AdicionarPaciente();
                        break;
                    case "2":
                        p.ListarPacientes();
                        break;
                    case "3":
                        p.AlterarPaciente();
                        break;
                    case "4":
                        p.AtenderPaciente();
                        break;
                    case "q":
                        Console.WriteLine("Saindo...");
                        sair = true;
                        break;
                    default:
                        Console.WriteLine("Opção inválida!");
                        Exibir();
                        break;
                }
            }
        }
    }
}
