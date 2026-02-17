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
    public class ClientRepository
    {

        public List<Client>GetAllClients()
        {
            var clienti = new List<Client>();

            using(var connection = DataBaseConnection.CreateConnection())
            {
                connection.Open();
                var cmd = new SqlCommand("SELECT Id, Nume, Prenume, Email, Telefon, TipAbonament FROM Clienti", connection);

                var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    clienti.Add(new Client
                    {
                        Id = Guid.Parse(reader["Id"].ToString()),
                        nume = reader["Nume"].ToString(),
                        prenume = reader["Prenume"].ToString(),
                        email = reader["Email"].ToString(),
                        telefon = reader["Telefon"].ToString(),
                        tipAbonament = reader["TipAbonament"].ToString()
                    });
                }
                connection.Close();
            }
            return clienti;
        }

        public void Add(Client client)
        {
            
            using(var connection = DataBaseConnection.CreateConnection())
            {
                connection.Open();
                var cmd = new SqlCommand("INSERT INTO Clienti(Id, Nume,Prenume, Email, Telefon, TipAbonament) VALUES (@Id, @Nume,@Prenume, @Email, @Telefon, @TipAbonament)",connection);

                cmd.Parameters.AddWithValue("@Id", client.Id);
                cmd.Parameters.AddWithValue("@Nume", client.nume);
                cmd.Parameters.AddWithValue("@Prenume", client.prenume);
                cmd.Parameters.AddWithValue("@Email", client.email);
                cmd.Parameters.AddWithValue("@Telefon", client.telefon);
                cmd.Parameters.AddWithValue("@TipAbonament", client.tipAbonament);

                cmd.ExecuteNonQuery();
                connection.Close();
            }
        }

        public void Update(Client client)
        {
            using(var connection = DataBaseConnection.CreateConnection())
            {
                connection.Open();
                var cmd = new SqlCommand("UPDATE Clienti SET Nume = @Nume,Prenume=@Prenume, Email = @Email, Telefon = @Telefon, TipAbonament = @TipAbonament WHERE Id = @Id", connection);

                cmd.Parameters.AddWithValue("@Id", client.Id);
                cmd.Parameters.AddWithValue("@Nume", client.nume);
                cmd.Parameters.AddWithValue("@Prenume", client.prenume);
                cmd.Parameters.AddWithValue("@Email", client.email);
                cmd.Parameters.AddWithValue("@Telefon", client.telefon);
                cmd.Parameters.AddWithValue("@TipAbonament", client.tipAbonament);

                cmd.ExecuteNonQuery();
                connection.Close();
            }
        }

        public void Delete(Guid id)
        {
            using (var connection = DataBaseConnection.CreateConnection())
            {
                connection.Open();
                var deleteRezervariCmd = new SqlCommand("DELETE FROM Rezervari WHERE ClientId = @Id", connection);
                deleteRezervariCmd.Parameters.AddWithValue("@Id", id);
                deleteRezervariCmd.ExecuteNonQuery();

                var deleteClientCmd = new SqlCommand("DELETE FROM Clienti WHERE Id = @Id", connection);
                deleteClientCmd.Parameters.AddWithValue("@Id", id);
                deleteClientCmd.ExecuteNonQuery();
                connection.Close();
            }
        }
    }
}
