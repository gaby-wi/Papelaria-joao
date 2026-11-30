
using AppPapelaria1.Config;
using AppPapelaria1.Model;
using Microsoft.AspNetCore.Razor.TagHelpers;
namespace AppPapelaria1.DAO;
    public class FornecedorDAO
    {
        private readonly Conexao _conexao;

        public FornecedorDAO(Conexao conexao)
        {
            _conexao = conexao;
        }

        public List<Fornecedor> Listar()
        {
            try
            {
                var lista = new List<Fornecedor>();

                // Buscando a Conexão com o banco de dados
                using var con = _conexao.GetConnection();


                string sql = "SELECT * FROM fornecedor";
                using var comando = con.CreateCommand();
                comando.CommandText = sql;

                using var leitor = comando.ExecuteReader();



                while (leitor.Read())
                {
                    var fornecedor = new Fornecedor();
                    fornecedor.Id = leitor.GetInt32("id_for");
                    fornecedor.Nome = leitor.GetString("nome_fantasia_for");
                    fornecedor.Telefone = leitor.GetString("telefone_for");
                    fornecedor.Email = leitor.GetString("email_for");
                    fornecedor.Cnpj = leitor.GetString("cnpj_for");
                    fornecedor.Endereco = leitor.GetString("endereco_for");


                    lista.Add(fornecedor);
                }


                return lista;
            }
            catch
            {
                throw;
            }
        }
    public void Inserir(Fornecedor fornecedor)
    {
        try
        {
           
            using var con = _conexao.GetConnection();
            string sql = @"INSERT INTO fornecedor
                (nome_fantasia_for, telefone_for, email_for, cnpj_for, endereco_for)
                VALUES
                (@Nome, @Telefone, @Email, @Cnpj, @Endereco)";

            using var comando = con.CreateCommand();
            comando.CommandText = sql;
            comando.Parameters.AddWithValue("@Nome", fornecedor.Nome);

            comando.Parameters.AddWithValue("@Telefone", fornecedor.Telefone);
            comando.Parameters.AddWithValue("@Email", fornecedor.Email);

            comando.Parameters.AddWithValue("@Cnpj", fornecedor.Cnpj);
            comando.Parameters.AddWithValue("@Endereco", fornecedor.Endereco);

            comando.ExecuteNonQuery();
        }
        catch
        {
            throw;
        }
    }

    public Fornecedor? ObterPorId(int id)
    {
        using var con = _conexao.GetConnection();
        const string sql = @"SELECT id_for, nome_fantasia_for, telefone_for,email_for ,cnpj_for, endereco_for
            FROM fornecedor
            WHERE id_for = @id";
        using var comando = con.CreateCommand();
        comando.CommandText = sql;
        comando.Parameters.AddWithValue("@id", id);
        using var leitor = comando.ExecuteReader();
        if (!leitor.Read())
        {
            return null;
        }
        return new Fornecedor
        {
            Id = leitor.GetInt32("id_for"),
            Nome = leitor.GetString("nome_fantasia_for"),
            Telefone = leitor.GetString("telefone_for"),
            Email = leitor.GetString("email_for"),
            Cnpj = leitor.GetString("cnpj_for"),
            Endereco = leitor.GetString("endereco_for"),

        };
    }
    public void Atualizar(Fornecedor fornecedor)
    {
        using var con = _conexao.GetConnection();
        const string sql = @"UPDATE fornecedor
            SET nome_fantasia_for = @nome,
               telefone_for = @telefone,
               email_for = @email,
               cnpj_for = @cnpj,
               endereco_for = @endereco,
            WHERE id_for = @id";

        using var comando = con.CreateCommand();
        comando.CommandText = sql;
        comando.Parameters.AddWithValue("@nome", fornecedor.Nome);
        comando.Parameters.AddWithValue("@telefone", fornecedor.Telefone);
        comando.Parameters.AddWithValue("@email", fornecedor.Email);
        comando.Parameters.AddWithValue("@cnpj", fornecedor.Cnpj);
        comando.Parameters.AddWithValue("@endereco", fornecedor.Endereco);
        comando.Parameters.AddWithValue("@id", fornecedor.Id);
        comando.ExecuteNonQuery();
    }

    public void Excluir(int id)
    {
        using var con = _conexao.GetConnection();
        const string sql = "DELETE FROM fornecedor WHERE id_for = @id";
        using var comando = con.CreateCommand();
        comando.CommandText = sql;
        comando.Parameters.AddWithValue("@id", id);
        comando.ExecuteNonQuery();

    }



}



