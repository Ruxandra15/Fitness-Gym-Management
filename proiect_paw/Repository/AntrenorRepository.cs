using proiect_paw.DataBase;
using proiect_paw.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace proiect_paw.Repository
{
   public class AntrenorRepository
    {
        public List<Antrenor> GetALL()
        {
            var antrenori = new List<Antrenor>();
            using (var connection = DataBaseConnection.CreateConnection())
            {
                connection.Open();
                var cmd= new SqlCommand("SELECT Id, Nume,Prenume,Specializare,Varsta,Email,Telefon FROM Antrenori", connection);
                var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    var antrenor = new Antrenor
                    {
                        Id = Guid.Parse(reader["Id"].ToString()),
                        Nume = reader["Nume"].ToString(),
                        Prenume = reader["Prenume"].ToString(),
                        Specializare = reader["Specializare"].ToString(),
                        Varsta = Int32.Parse(reader["Varsta"].ToString()),
                        Email = reader["Email"].ToString(),
                        Telefon = reader["Telefon"].ToString()
                    };
                    antrenori.Add(antrenor);
                }
            }
            return antrenori;
        }

        public void Add(Antrenor antrenor)
        {
            using (var connection = DataBaseConnection.CreateConnection())
            {
                connection.Open();
                var cmd = new SqlCommand("INSERT INTO Antrenori(Id, Nume,Prenume,Specializare,Varsta,Email,Telefon) VALUES (@Id, @Nume,@Prenume,@Specializare,@Varsta, @Email, @Telefon)", connection);

                cmd.Parameters.AddWithValue("@Id", antrenor.Id);
                cmd.Parameters.AddWithValue("@Nume", antrenor.Nume);
                cmd.Parameters.AddWithValue("@Prenume", antrenor.Prenume);
                cmd.Parameters.AddWithValue("@Specializare", antrenor.Specializare);
                cmd.Parameters.AddWithValue("@Varsta", antrenor.Varsta);
                cmd.Parameters.AddWithValue("@Email", antrenor.Email);
                cmd.Parameters.AddWithValue("@Telefon", antrenor.Telefon);


                cmd.ExecuteNonQuery();
                connection.Close();
            }
        }

        public void Update(Antrenor antrenor)
        {
            using(var connection = DataBaseConnection.CreateConnection())
            {
                connection.Open();
                var cmd = new SqlCommand("UPDATE Antrenori SET Nume=@Nume,Prenume=@Prenume,Specializare=@Specializare,Varsta=@Varsta,Email=@Email,Telefon=@Telefon WHERE Id=@Id", connection);

                cmd.Parameters.AddWithValue("@Id", antrenor.Id);
                cmd.Parameters.AddWithValue("@Nume", antrenor.Nume);
                cmd.Parameters.AddWithValue("@Prenume", antrenor.Prenume);
                cmd.Parameters.AddWithValue("@Specializare", antrenor.Specializare);
                cmd.Parameters.AddWithValue("@Varsta", antrenor.Varsta);
                cmd.Parameters.AddWithValue("@Email", antrenor.Email);
                cmd.Parameters.AddWithValue("@Telefon", antrenor.Telefon);


                cmd.ExecuteNonQuery();
                connection.Close();
            }
        }

        public void Delete(Guid Id)
        {
            using (var connection = DataBaseConnection.CreateConnection())
            {
                connection.Open();
                var deleteRezervariCmd = new SqlCommand("DELETE FROM Rezervari WHERE InstructorId = @Id", connection);
                deleteRezervariCmd.Parameters.AddWithValue("@Id", Id);
                deleteRezervariCmd.ExecuteNonQuery();

                var deleteAntrenorCmd = new SqlCommand("DELETE FROM Antrenori WHERE Id = @Id", connection);
                deleteAntrenorCmd.Parameters.AddWithValue("@Id", Id);
                deleteAntrenorCmd.ExecuteNonQuery();
                connection.Close();
            }
        }
        
   }
}
