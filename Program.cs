using System.Runtime.InteropServices;

public class Program
{
    public static void Main(string[] args)
    {

        string opt;
         
        do
        {
            

            Console.WriteLine("Bem Vindo ao Sistemas de filas Hospitalares");
            Console.WriteLine("Escolha uma opção:");
            Console.WriteLine("---------------------");
            Console.WriteLine("1 - Cadastrar Paciente");
            Console.WriteLine("2 - Listar Pacientes");
            Console.WriteLine("3 - Atender os Dados");
            Console.WriteLine("4 - Alterar os dados cadastrais do paciente");
            opt = Console.ReadLine().ToUpper();

            switch (opt)
            {
                case "1":
                    Console.WriteLine("Digite o Nome do Paciente:");
                    string n = Console.ReadLine();
                    Console.WriteLine("Tem Prioridade? (S/N)");
                    string p = Console.ReadLine().ToUpper();
                    if (p == "S")
                    {
                        bool aux = true;
                        Paciente paciente = new Paciente(n, aux);
                        Console.WriteLine("Paciente cadastrado com sucesso");
                        paciente.cadastrarPaciente();

                    }
                    else if (p == "N")
                    {
                        bool aux = false;
                        Paciente paciente = new Paciente(n, aux);
                        Console.WriteLine("Paciente cadastrado com sucesso");
                        paciente.cadastrarPaciente();
                    }
                    break;
                case "2":
                    Paciente pp = new Paciente();
                    pp.listarPacienres();
                    break;
                case "3":
                   Paciente modelo = new Paciente();
                    modelo.atenderPaciente();
                    break;
                case "4":
                    Paciente alterar = new Paciente();
                    alterar.alterarDados();
                    break;

                default:
                    Console.WriteLine("OPÇÃO INVALIDA");
                    break;
            }


        } while (opt != "Q");








    }
}