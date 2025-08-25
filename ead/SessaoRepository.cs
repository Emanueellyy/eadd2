namespace ead
using System.Data.SqlClient;

public class SessaoRepository
{
    private string connectionString = @"Server=localhost;Database=CinemaDB;Trusted_Connection=True;";

    public void Cadastrar(Sessao sessao)
    {
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            string sql = "INSERT INTO Sessoes (IdFilme, Data, Hora) VALUES (@idFilme, @data, @hora)";
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@idFilme", sessao.IdFilme);
            cmd.Parameters.AddWithValue("@data", sessao.Data);
            cmd.Parameters.AddWithValue("@hora", sessao.Hora);
            conn.Open();
            cmd.ExecuteNonQuery();
        }
    }

    public List<Sessao> ListarPorFilme(int idFilme)
    {
        List<Sessao> sessoes = new List<Sessao>();
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            string sql = "SELECT * FROM Sessoes WHERE IdFilme = @idFilme";
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@idFilme", idFilme);
            conn.Open();
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                sessoes.Add(new Sessao
                {
                    IdSessao = (int)reader["IdSessao"],
                    IdFilme = (int)reader["IdFilme"],
                    Data = (DateTime)reader["Data"],
                    Hora = (TimeSpan)reader["Hora"]
                });
            }
        }
        return sessoes;
    }

    public void Atualizar(Sessao sessao)
    {
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            string sql = "UPDATE Sessoes SET Data = @data, Hora = @hora WHERE IdSessao = @id";
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@data", sessao.Data);
            cmd.Parameters.AddWithValue("@hora", sessao.Hora);
            cmd.Parameters.AddWithValue("@id", sessao.IdSessao);
            conn.Open();
            cmd.ExecuteNonQuery();
        }
    }

    public void Excluir(int idSessao)
    {
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            string sql = "DELETE FROM Sessoes WHERE IdSessao = @id";
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", idSessao);
            conn.Open();
            cmd.ExecuteNonQuery();
        }
    }
}
