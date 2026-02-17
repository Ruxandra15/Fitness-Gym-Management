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
    public class RezervareRepository
    {
       
        public List<Rezervare> GetRezervarByClientId(Guid clientId)
        {
            var rezervari = new List<Rezervare>();

            using (var connection = DataBaseConnection.CreateConnection())
            {
                connection.Open();
                var cmd = new SqlCommand(@"
            SELECT r.*, a.Nume AS NumeInstructor
            FROM Rezervari r
            JOIN Antrenori a ON r.InstructorId = a.Id WHERE r.ClientId=@ClientId", connection);
                
                cmd.Parameters.AddWithValue("@ClientId", clientId);

                var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    var r = new Rezervare
                    {
                        Id = Guid.Parse(reader["Id"].ToString()),
                        Data = DateTime.Parse(reader["Data"].ToString()),
                        Ora = TimeSpan.Parse(reader["Ora"].ToString()),
                        ClientId = Guid.Parse(reader["ClientId"].ToString()),
                        InstructorId = Guid.Parse(reader["InstructorId"].ToString()),
                        NumeAntrenor = reader["NumeInstructor"].ToString()

                    };
                    rezervari.Add(r);
                }
                connection.Close();
            }
            return rezervari;

        }

        
        public List<Rezervare> GetAll()
        {
            var rezervari = new List<Rezervare>();

            using (var connection = DataBaseConnection.CreateConnection())
            {
                connection.Open();
                var cmd = new SqlCommand(@"
            SELECT r.*, a.Nume AS NumeInstructor
            FROM Rezervari r
            JOIN Antrenori a ON r.InstructorId = a.Id ", connection);

                var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    var r = new Rezervare
                    {
                        Id = Guid.Parse(reader["Id"].ToString()),
                        Data = DateTime.Parse(reader["Data"].ToString()),
                        Ora = TimeSpan.Parse(reader["Ora"].ToString()),
                        ClientId = Guid.Parse(reader["ClientId"].ToString()),
                        InstructorId = Guid.Parse(reader["InstructorId"].ToString()),
                        NumeAntrenor = reader["NumeInstructor"].ToString()

                    };
                    rezervari.Add(r);
                }
                connection.Close();
            }

            return rezervari;

        }

        public void Add(Rezervare rezervare)
        {
            using(var connection = DataBaseConnection.CreateConnection())
            {
                connection.Open();
                var cmd = new SqlCommand(
                    "INSERT INTO Rezervari (Id, Data, Ora,ClientId,InstructorId) VALUES (@Id,@Data, @Ora,@ClientId,@InstructorId)",
                    connection);

                cmd.Parameters.AddWithValue("@Id", rezervare.Id);
                cmd.Parameters.AddWithValue("@Data", rezervare.Data);
                cmd.Parameters.AddWithValue("@Ora", rezervare.Ora);
                cmd.Parameters.AddWithValue("@ClientId", rezervare.ClientId);
                cmd.Parameters.AddWithValue("@InstructorId", rezervare.InstructorId);

                cmd.ExecuteNonQuery();
                connection.Close();
            }
        }

        public void Update(Rezervare rezervare)
        {
            using (var connection = DataBaseConnection.CreateConnection())
            {
                connection.Open();
                var command = new SqlCommand(@"UPDATE Rezervari SET Data = @Data, Ora = @Ora, ClientId = @ClientId,InstructorId = @InstructorId WHERE Id=@Id", connection);

                command.Parameters.AddWithValue("@Id", rezervare.Id);
                command.Parameters.AddWithValue("@Data", rezervare.Data);
                command.Parameters.AddWithValue("@Ora", rezervare.Ora);
                command.Parameters.AddWithValue("@ClientId", rezervare.ClientId);
                command.Parameters.AddWithValue("@InstructorId", rezervare.InstructorId);

                command.ExecuteNonQuery();
                connection.Close();
            }
        }

        public void Delete(Guid id)
        {
            using (var connection = DataBaseConnection.CreateConnection())
            {
                connection.Open();
                var command = new SqlCommand("DELETE FROM Rezervari WHERE Id = @Id", connection);
                command.Parameters.AddWithValue("@Id", id);

                command.ExecuteNonQuery();
                connection.Close();
            }
        }

        
        public List<RezervareView> GetRezervariByAntrenorId(Guid antrenorId)
        {
            var rezervari = new List<RezervareView>();
            using (var connection = DataBaseConnection.CreateConnection())
            {
                connection.Open();
                var cmd = new SqlCommand(@"
            SELECT r.Data, r.Ora, c.Nume AS NumeClient
            FROM Rezervari r
            JOIN Clienti c ON r.ClientId = c.Id
            WHERE r.InstructorId = @InstructorId", connection);

                cmd.Parameters.AddWithValue("@InstructorId", antrenorId);

                var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    rezervari.Add(new RezervareView
                    {
                        Data = DateTime.Parse(reader["Data"].ToString()),
                        Ora = TimeSpan.Parse(reader["Ora"].ToString()),
                        NumeClient = reader["NumeClient"].ToString()
                    });

                }
                connection.Close();
            }
            return rezervari;

        }


        public List<RezervareView> GetAllRezervariView()
        {
            var rezervari = new List<RezervareView>();

            using (var connection = DataBaseConnection.CreateConnection())
            {
                connection.Open();
                var cmd = new SqlCommand(@"
            SELECT r.Data, r.Ora, 
                   c.Nume AS NumeClient, 
                   a.Nume AS NumeAntrenor
            FROM Rezervari r
            JOIN Clienti c ON r.ClientId = c.Id
            JOIN Antrenori a ON r.InstructorId = a.Id", connection);

                var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    rezervari.Add(new RezervareView
                    {
                        Data = DateTime.Parse(reader["Data"].ToString()),
                        Ora = TimeSpan.Parse(reader["Ora"].ToString()),
                        NumeClient = reader["NumeClient"].ToString(),
                        NumeAntrenor = reader["NumeAntrenor"].ToString()
                    });
                }

                connection.Close();
            }

            return rezervari;
        }

    }
}
