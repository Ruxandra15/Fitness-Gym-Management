using proiect_paw.Models;
using proiect_paw.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace proiect_paw.Services
{
    public class ClientService
    {
        private readonly ClientRepository _repo;

        public ClientService()
        {
            _repo = new ClientRepository();
        }

        public List<Client>GetAllClients()
        {
            return _repo.GetAllClients();
        }

        public void AddClient(Client client)
        {
            if (string.IsNullOrWhiteSpace(client.nume))
                throw new Exception("Numele nu poate fi gol.");
            if (string.IsNullOrWhiteSpace(client.prenume))
                throw new Exception("Prenumele nu poate fi gol.");
            if (string.IsNullOrWhiteSpace(client.email))
                throw new Exception("Email-ul nu poate fi gol.");
            if (string.IsNullOrWhiteSpace(client.telefon))
                throw new Exception("Telefonul nu poate fi gol.");
            if (string.IsNullOrWhiteSpace(client.tipAbonament))
                throw new Exception("Trebuie ales un tip de abonament.");

            if (!Regex.IsMatch(client.telefon, @"^\d{10}$"))
                throw new Exception("Telefonul trebuie să conțină exact 10 cifre.");

           
            var emailPattern = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";
            if (!Regex.IsMatch(client.email, emailPattern))
                throw new Exception("Email-ul nu este într-un format valid.");

            _repo.Add(client);
        }

        public void DeleteClient(Guid id)
        {
            var client = _repo.GetAllClients().Find(c => c.Id == id);
            if (client == null)
                throw new Exception("Clientul nu a fost găsit.");

            _repo.Delete(id);
        }

        public void Update(Client client)
        {
            _repo.Update(client);
        }
    }
}
