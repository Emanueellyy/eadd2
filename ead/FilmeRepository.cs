namespace ead
using System.Data.SqlClient;

public class FilmeRepository
{
    private string connectionString = @"Server=localhost;Database=CinemaDB;Trusted_Connection=True;";

    public void Cadastrar(Filme filme)
    {
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            string sql = "INSERT INTO Filmes (Titulo, Genero, Ano) VALUES (@titulo, @genero, @ano)";
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@titulo", filme.Titulo);
            cmd.Parameters.AddWithValue("@genero", filme.Genero);
            cmd.Parameters.AddWithValue("@ano", filme.Ano);
            conn.Open();
            cmd.ExecuteNonQuery();
        }
    }

    public List<Filme> Listar()
    {
        List<Filme> filmes = new List<Filme>();
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            string sql = "SELECT * FROM Filmes";
            SqlCommand cmd = new SqlCommand(sql, conn);
            conn.Open();
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                filmes.Add(new Filme
                {
                    IdFilme = (int)reader["IdFilme"],
                    Titulo = reader["Titulo"].ToString(),
                    Genero = reader["Genero"].ToString(),
                    Ano = (int)reader["Ano"]
                });
            }
        }
        return filmes;
    }

    public void Atualizar(Filme filme)
    {
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            string sql = "UPDATE Filmes SET Titulo = @titulo, Genero = @genero, Ano = @ano WHERE IdFilme = @id";
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@titulo", filme.Titulo);
            cmd.Parameters.AddWithValue("@genero", filme.Genero);
            cmd.Parameters.AddWithValue("@ano", filme.Ano);
            cmd.Parameters.AddWithValue("@id", filme.IdFilme);
            conn.Open();
            cmd.ExecuteNonQuery();
        }
    }

    public void Excluir(int idFilme)
    {
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            string sql = "DELETE FROM Filmes WHERE IdFilme = @id";
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", idFilme);
            conn.Open();
            cmd.ExecuteNonQuery();
        }
    }
}
