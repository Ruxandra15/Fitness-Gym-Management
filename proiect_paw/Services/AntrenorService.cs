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
    public class AntrenorService
    {
        private readonly AntrenorRepository _repo;
        public AntrenorService()
        {
            _repo = new AntrenorRepository();
        }

        public List<Antrenor> GetAll()
        {
            return _repo.GetALL();
        }

        public void Add(Antrenor antrenor)
        {
            if (string.IsNullOrWhiteSpace(antrenor.Nume))
                throw new Exception("Numele nu poate fi gol.");
            if (string.IsNullOrWhiteSpace(antrenor.Prenume))
                throw new Exception("Prenumele nu poate fi gol.");
            if (string.IsNullOrWhiteSpace(antrenor.Specializare))
                throw new Exception("Specializarea nu poate fi goala.");
            if (string.IsNullOrWhiteSpace(antrenor.Varsta.ToString()))
                throw new Exception("Varsta nu poate fi gol.");
            if (string.IsNullOrWhiteSpace(antrenor.Email))
                throw new Exception("Email-ul nu poate fi gol.");
            if (string.IsNullOrWhiteSpace(antrenor.Telefon))
                throw new Exception("Telefonul nu poate fi gol.");

            if (!Regex.IsMatch(antrenor.Telefon, @"^\d{10}$"))
                throw new Exception("Telefonul trebuie să conțină exact 10 cifre.");

            var emailPattern = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";
            if (!Regex.IsMatch(antrenor.Email, emailPattern))
                throw new Exception("Email-ul nu este într-un format valid.");
            _repo.Add(antrenor);
        }

        public void Update(Antrenor antrenor)
        {
            _repo.Update(antrenor);
        }

        public void DeleteAntrenor(Guid id)
        {
            var antrenor = _repo.GetALL().Find(a => a.Id == id);//find itereaza pana gaseste primul element care respecta conditia ,altfel returneaza null
            if (antrenor == null)
                throw new Exception("Antrenorul nu a fost găsit.");

            _repo.Delete(id);
        }
    }
}
