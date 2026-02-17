using proiect_paw.DataBase;
using proiect_paw.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace proiect_paw.Repository
{
    public class UtilizatorRepository
    {

        public void AdaugaUtilizator(Utilizator utilizator)
        {
            using(var connection = DataBaseConnection.CreateConnection())
            {
                connection.Open();
                var cmd = new SqlCommand(@"INSERT INTO Utilizatori (Id, Username, Parola, Rol, RefId)
                                 VALUES (@Id, @Username, @Parola, @Rol, @RefId)", connection);
                cmd.Parameters.AddWithValue("@Id", utilizator.Id);
                cmd.Parameters.AddWithValue("@Username", utilizator.Username);
                cmd.Parameters.AddWithValue("@Parola", utilizator.Parola);
                cmd.Parameters.AddWithValue("@Rol", utilizator.Rol);
                cmd.Parameters.AddWithValue("@RefId", (object)utilizator.RefId ?? DBNull.Value);

                cmd.ExecuteNonQuery();
                connection.Close();

                
            }
        }

       
        public Utilizator GetByUsernameAndPassword(string username,string parola)
        {
            using (var connection = DataBaseConnection.CreateConnection())
            {
                connection.Open();
                var cmd = new SqlCommand(@"SELECT * FROM Utilizatori WHERE Username = @Username AND Parola = @Parola", connection);
                cmd.Parameters.AddWithValue("@Username", username);
                cmd.Parameters.AddWithValue("@Parola", parola);

                var reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    return new Utilizator
                    {
                        Id = Guid.Parse(reader["Id"].ToString()),
                        Username = reader["Username"].ToString(),
                        Parola = reader["Parola"].ToString(),
                        Rol = reader["Rol"].ToString(),
                        RefId = reader["RefId"] == DBNull.Value ? null : (Guid?)Guid.Parse(reader["RefId"].ToString())
                        
                    };
                }
                return null;
            }
        }

        public void UpdateParola(Utilizator utilizator)
        {
            using(var connection = DataBaseConnection.CreateConnection())
            {
                connection.Open();
                var cmd = new SqlCommand("UPDATE Utilizatori SET Parola = @Parola WHERE Id = @Id", connection);
                cmd.Parameters.AddWithValue("@Parola", utilizator.Parola);
                cmd.Parameters.AddWithValue("@Id", utilizator.Id);
                cmd.ExecuteNonQuery();
                connection.Close();
            }
        }
    }
}
