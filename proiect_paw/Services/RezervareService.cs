using proiect_paw.Models;
using proiect_paw.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace proiect_paw.Services
{
    public class RezervareService
    {
        private readonly RezervareRepository _repo;

        public RezervareService()
        {
            _repo = new RezervareRepository();
        }

        public void AddRezervare(Rezervare rezervare)
        {
            if (rezervare.Data < DateTime.Today)
                throw new Exception("Data nu poate fi în trecut.");

            if (rezervare.Ora.TotalHours < 7 || rezervare.Ora.TotalHours > 22)
                throw new Exception("Ora trebuie să fie între 07:00 și 22:00.");

            var rezervariExistente = _repo.GetAll();
            var rezervareConflict = rezervariExistente
                .FirstOrDefault(r => r.Data == rezervare.Data && r.Ora == rezervare.Ora && r.InstructorId == rezervare.InstructorId);
            if (rezervareConflict != null)
                throw new Exception("Există deja o rezervare la această dată și oră pentru acest antrenor.");


            _repo.Add(rezervare);
        }

        public void UpdateRezervare(Rezervare rezervare)
        {
            if (rezervare.Data < DateTime.Today)
                throw new Exception("Data nu poate fi în trecut.");

            if (rezervare.Ora.TotalHours < 7 || rezervare.Ora.TotalHours > 22)
                throw new Exception("Ora trebuie să fie între 07:00 și 22:00.");

            // Permite mai multe rezervări la aceeași dată și oră, dar pentru antrenori diferiți
            var rezervariExistente = _repo.GetAll();
            var rezervareConflict = rezervariExistente
                .FirstOrDefault(r => r.Data == rezervare.Data && r.Ora == rezervare.Ora && r.InstructorId == rezervare.InstructorId && r.Id != rezervare.Id);
            if (rezervareConflict != null)
                throw new Exception("Există deja o rezervare la această dată și oră pentru acest antrenor.");

            _repo.Update(rezervare);
        }

        public void DeleteRezervare(Guid id)
        {
            // Adăugați orice validare dorită înainte de ștergere
            //În loc să ții întreaga instanță a obiectului Rezervare pentru a o șterge, trimiți doar Guid-ul rezervării. Apoi, în interiorul metodei, se caută rezervarea respectivă în baza de date folosind acest id și se șterge.
            var rezervare = _repo.GetAll().FirstOrDefault(r => r.Id == id);
            if (rezervare == null)
                throw new Exception("Rezervarea nu a fost găsită.");

            _repo.Delete(id);
        }

        public List<Rezervare>GetRezervariByClient(Guid clientId)
        {
            return _repo.GetRezervarByClientId(clientId);
        }

        public List<RezervareView> GetRezervariByAntrenor(Guid antrenorId)
        {
            return _repo.GetRezervariByAntrenorId(antrenorId);
        }

        public List<RezervareView> GetAllRezervariView()
        {
            return _repo.GetAllRezervariView();
        }

    }
}
