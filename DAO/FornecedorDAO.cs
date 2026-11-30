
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
                (nome_fantasia_for, telefone_for, endereco_for, cnpj_for, email_for)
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

    //public Fornecedor? ObterPorId(int id)
    //{
    //    using var con = _conexao.GetConnection();
    //    const string sql = @"SELECT id_for, nome_fantasia_for, telefone_for,endereco_for,cnpj_for, email_for
    //        FROM fornecedor
    //        WHERE id_for = @id";
    //    using var comando = con.CreateCommand();
    //    comando.CommandText = sql;
    //    comando.Parameters.AddWithValue("@id", id);
    //    using var leitor = comando.ExecuteReader();
    //    if (!leitor.Read())
    //    {
    //        return null;
    //    }
    //    return new Fornecedor
    //    {
    //        Id = leitor.GetInt32("id_for"),
    //        Nome = leitor.GetString("nome_fantasia_for"),
    //        Telefone = leitor.GetString("telefone_for"),
    //        Endereco = leitor.GetString("endereco_for"),
    //        Cnpj = leitor.GetString("cnpj_for"),
    //        Email = leitor.GetString("email_for"),
           
    //    };
    //}
    //public void Atualizar(Processo processo)
    //{
    //    using var con = _conexao.GetConnection();
    //    const string sql = @"UPDATE processos
    //        SET numero_pro = @numero,
    //           data_pro = @data,
    //           interessado_pro = @interessado,
    //           assunto_pro = @assunto,
    //           descricao_pro = @descricao,
    //           situacao_pro = @situacao
    //        WHERE id_pro = @id";

    //    using var comando = con.CreateCommand();
    //    comando.CommandText = sql;
    //    comando.Parameters.AddWithValue("@numero", processo.Numero);
    //    comando.Parameters.AddWithValue("@data",
    //    processo.Data!.Value.ToDateTime(TimeOnly.MinValue));
    //    comando.Parameters.AddWithValue("@assunto", processo.Assunto);
    //    comando.Parameters.AddWithValue("@descricao", processo.Descricao);
    //    comando.Parameters.AddWithValue("@situacao", processo.Situacao);
    //    comando.Parameters.AddWithValue("@id", processo.Id);
    //    comando.ExecuteNonQuery();
    //}

    //public void Excluir(int id)
    //{
    //    using var con = _conexao.GetConnection();
    //    const string sql = "DELETE FROM processos WHERE id_pro = @id";
    //    using var comando = con.CreateCommand();
    //    comando.CommandText = sql;
    //    comando.Parameters.AddWithValue("@id", id);
    //    comando.ExecuteNonQuery();

    //}



}



