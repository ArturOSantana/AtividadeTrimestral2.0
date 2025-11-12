
using System.ComponentModel;
using System.Reflection.Emit;
using MySql.Data.MySqlClient;
class Paciente
{
    public string nome { set; get; }
    public bool prioridade { set; get; }


    MySqlConnection conexao = new MySqlConnection("server=127.0.0.1;uid=root;pwd=root;database=hospital");
    public Paciente(string n = "", bool p = false) // CRIA O PACIENTE
    {
        nome = n;
        prioridade = p;
    }

    public void cadastrarPaciente()
    {
        try
        {
            conexao.Open();
            string sql = "INSERT INTO pacientes(nome,prioridade) VALUES (@nome,@prioridade)";
            using MySqlCommand cmd = new MySqlCommand(sql, conexao);
            cmd.Parameters.AddWithValue("@nome", nome);
            cmd.Parameters.AddWithValue("@prioridade", prioridade);
            cmd.ExecuteNonQuery();


        }
        catch (Exception erroAdd)
        {
            Console.WriteLine("Erro ao Adicionar" + erroAdd.Message);
        }
        conexao.Close();

    }


    public void listarPacienres()
    {
        try
        {
            conexao.Open();
            string sql = "SELECT * FROM pacientes ORDER BY prioridade DESC";
            MySqlCommand cmd = new MySqlCommand(sql, conexao);
            MySqlDataReader rdr = cmd.ExecuteReader();

            while (rdr.Read())
            {
                int id = Convert.ToInt32(rdr["id"]);
                string nome = rdr.GetString("nome");
                bool p = Convert.ToBoolean(rdr["prioridade"]);
                if (p == true)
                {
                    Console.WriteLine($"ID:{id} | NOME: {nome}| PRIORIDADE?: SIM");
                }
                else
                {
                    Console.WriteLine($"ID:{id} | NOME: {nome}| PRIORIDADE?: NÃO");
                }
            }
            rdr.Close();

        }
        catch (Exception erroAoListar)
        {
            Console.WriteLine("Erro ao lista os pacientes" + erroAoListar.Message);
        }
        conexao.Close();
    }

    public void atenderPaciente()
    {
        try
        {
            conexao.Open();
            Console.WriteLine("Atendendo...");
            string sql = "SELECT * FROM pacientes ORDER BY prioridade DESC LIMIT 1";
            using MySqlCommand cmd = new MySqlCommand(sql, conexao);
            using MySqlDataReader rdr = cmd.ExecuteReader();
            while (rdr.Read())
            {
                int id = Convert.ToInt32(rdr["id"]);
                string nome = rdr.GetString("nome");
                bool p = Convert.ToBoolean(rdr["prioridade"]);
                if (p == true)
                {
                    Console.WriteLine($"ID:{id} | NOME: {nome}| PRIORIDADE?: SIM");
                }
                else
                {
                    Console.WriteLine($"ID:{id} | NOME: {nome}| PRIORIDADE?: NÃO");
                }
            }
            rdr.Close();

            Console.WriteLine("Paciente foiAtendido... REMOVENDO DA FILA");
            string sqldelete = "DELETE FROM pacientes ORDER BY prioridade DESC LIMIT 1";
            using MySqlCommand cmd2 = new MySqlCommand(sqldelete, conexao);
            cmd2.ExecuteNonQuery();

        }
        catch (Exception erroaoAtender)
        {

            Console.WriteLine("Erro ao atender Paciente" + erroaoAtender.Message);
        }
        conexao.Close();


    }


    public void alterarDados()
    {
        string aux;
       
        do
        {
            Console.WriteLine("Qual o ID do Paciente que quer alterar ?");
            int key = int.Parse(Console.ReadLine());
            buscarPaciente(key);
            Console.WriteLine("Esse é o Paciente que você quer alterar ? (S/N)");
            aux = Console.ReadLine().ToUpper();
            if (aux == "S")
            {
                try
                {
                    conexao.Open();
                    string sql = alterardor();
                    if (sql == "UPDATE pacientes SET nome = @novonome WHERE id = @id")
                    {
                        Console.WriteLine("Qual o novo nome?");
                        string resp = Console.ReadLine().ToUpper();
                        using MySqlCommand cmd = new MySqlCommand(sql, conexao);
                        cmd.Parameters.AddWithValue("@id", key);
                        cmd.Parameters.AddWithValue("@novonome", resp);
                        cmd.ExecuteNonQuery();
                        Console.WriteLine("Alterado com sucesso");

                    }
                    else
                    {

                        using MySqlCommand cmd = new MySqlCommand(sql, conexao);
                        cmd.Parameters.AddWithValue("@id", key);
                        cmd.ExecuteNonQuery();
                        Console.WriteLine("Alterado com sucesso");

                    }




                }
                catch (Exception erroalterar)
                {
                    Console.WriteLine("ERRO  NO ALTERAR " + erroalterar.Message);
                }
                conexao.Close();


            }
          




        } while (aux != "S");
    }

    private string alterardor()
    {
        Console.WriteLine("Escolha o que quer alterar?");
        Console.WriteLine("1 - Nome");
        Console.WriteLine("2 - Colocar como Prioridade");
        Console.WriteLine("3 - Tirar Prioridade");
        Console.WriteLine("Escolha o que quer alterar?");
        string resp = Console.ReadLine().ToUpper();
        string sql = "";
        switch (resp)
        {
            case "1":
                sql = "UPDATE pacientes SET nome = @novonome WHERE id = @id";
                break;
            case "2":
                sql = "UPDATE pacientes SET prioridade = true WHERE id = @id";
                break;
            case "3":
                sql = "UPDATE pacientes SET prioridade = false WHERE id = @id";
                break;
        }
        return sql;
    }

    private void buscarPaciente(int id)
    {
        try
        {
            conexao.Open();
            string pacienteEscolhido;
            string sql = "SELECT * FROM pacientes WHERE id = @id";
            MySqlCommand cmd = new MySqlCommand(sql, conexao);
            cmd.Parameters.AddWithValue("@id", id);
            MySqlDataReader rdr = cmd.ExecuteReader();
            while (rdr.Read())
            {
                int idpac = Convert.ToInt32(rdr["id"]);
                string nome = rdr.GetString("nome");
                bool p = Convert.ToBoolean(rdr["prioridade"]);
                if (p == true)
                {
                    Console.WriteLine($"ID:{idpac} | NOME: {nome}| PRIORIDADE?: SIM");

                }
                else
                {
                    Console.WriteLine($"ID:{idpac} | NOME: {nome}| PRIORIDADE?: NÃO");


                }
                ;
            }
            rdr.Close();
        }
        catch (Exception ErronaBusca)
        {
            Console.WriteLine("erro ao buscar Paciente" + ErronaBusca.Message);
        }
        conexao.Close();

    }

}