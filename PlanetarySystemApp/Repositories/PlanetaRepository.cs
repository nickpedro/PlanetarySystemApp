using PlanetarySystemApp.Models;
using PlanetarySystemApp.Utils;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace PlanetarySystemApp.Repositories
{
    public class PlanetaRepository
    {
        // Método para inserir um novo planeta no banco de dados
        public void Inserir(Planeta planeta)
        {
            using (SqlConnection conn = DbConnectionFactory.CreateConnection())
            {
                conn.Open();
                string query = @"INSERT INTO Planetas (Nome, TemLuas, QuantidadeLuas, Elementos, Descricao, UrlImagem) VALUES (@Nome, @TemLuas, @QuantidadeLuas, @Elementos, @Descricao, @UrlImagem)";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Nome", planeta.Nome);
                    cmd.Parameters.AddWithValue("@TemLuas", planeta.TemLuas);
                    cmd.Parameters.AddWithValue("@QuantidadeLuas", planeta.QuantidadeLuas);
                    cmd.Parameters.AddWithValue("@Elementos", (object)planeta.Elementos ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Descricao", (object)planeta.Descricao ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@UrlImagem", (object)planeta.UrlImagem ?? DBNull.Value);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        // Método para listar todos os planetas do banco de dados
        public List<Planeta> ListarTodos()
        {
            List<Planeta> planetas = new List<Planeta>();

            using (SqlConnection conn = DbConnectionFactory.CreateConnection())
            {
                conn.Open();
                string query = "SELECT Id, Nome, TemLuas, QuantidadeLuas, Elementos, Descricao, UrlImagem FROM Planetas";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Planeta planeta = new Planeta
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            Nome = reader["Nome"].ToString(),
                            TemLuas = Convert.ToBoolean(reader["TemLuas"]),
                            QuantidadeLuas = Convert.ToInt32(reader["QuantidadeLuas"]),
                            Elementos = reader["Elementos"] == DBNull.Value ? null : reader["Elementos"].ToString(),
                            Descricao = reader["Descricao"] == DBNull.Value ? null : reader["Descricao"].ToString(),
                            UrlImagem = reader["UrlImagem"] == DBNull.Value ? null : reader["UrlImagem"].ToString()
                        };
                        planetas.Add(planeta);
                    }
                }
            }
            return planetas;
        }

        // Método para atualizar um planeta existente no banco de dados
        public void Atualizar(Planeta planeta)
        {
            using (SqlConnection conn = DbConnectionFactory.CreateConnection())
            {
                conn.Open();

                string query = @"UPDATE Planetas SET Nome = @Nome, TemLuas = @TemLuas, QuantidadeLuas = @QuantidadeLuas, Elementos = @Elementos, Descricao = @Descricao, UrlImagem = @UrlImagem WHERE Id = @Id";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", planeta.Id);
                    cmd.Parameters.AddWithValue("@Nome", planeta.Nome);
                    cmd.Parameters.AddWithValue("@TemLuas", planeta.TemLuas);
                    cmd.Parameters.AddWithValue("@QuantidadeLuas", planeta.QuantidadeLuas);
                    cmd.Parameters.AddWithValue("@Elementos", (object)planeta.Elementos ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Descricao", (object)planeta.Descricao ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@UrlImagem", (object)planeta.UrlImagem ?? DBNull.Value);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        // Método para excluir um planeta do banco de dados
        public void Excluir(int id)
        {
            using (SqlConnection conn = DbConnectionFactory.CreateConnection())
            {
                conn.Open();

                string query = "DELETE FROM Planetas WHERE Id = @Id";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // Método para buscar um planeta por ID no banco de dados
        public Planeta BuscarPorId(int id)
        {
            using (SqlConnection conn = DbConnectionFactory.CreateConnection())
            {
                conn.Open();

                string query = @"SELECT Id, Nome, TemLuas, QuantidadeLuas, Elementos, Descricao, UrlImagem
                                 FROM Planetas
                                 WHERE Id = @Id";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", id);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Planeta
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                Nome = reader["Nome"].ToString(),
                                TemLuas = Convert.ToBoolean(reader["TemLuas"]),
                                QuantidadeLuas = Convert.ToInt32(reader["QuantidadeLuas"]),
                                Elementos = reader["Elementos"] == DBNull.Value ? null : reader["Elementos"].ToString(),
                                Descricao = reader["Descricao"] == DBNull.Value ? null : reader["Descricao"].ToString(),
                                UrlImagem = reader["UrlImagem"] == DBNull.Value ? null : reader["UrlImagem"].ToString()
                            };
                        }
                    }
                }
            }

            return null;
        }
    }
}
