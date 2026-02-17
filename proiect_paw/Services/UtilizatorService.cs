using proiect_paw.Models;
using proiect_paw.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace proiect_paw.Services
{
    public class UtilizatorService
    {
        private readonly UtilizatorRepository _repo;

        public UtilizatorService()
        {
            _repo = new UtilizatorRepository();
        }

        public void AdaugaUtilizator(Utilizator utilizator)
        {
            _repo.AdaugaUtilizator(utilizator);
        }

        public Utilizator Login(string username,string parola)
        {
            return _repo.GetByUsernameAndPassword(username, parola);
        }

        public void UpdateParola(Utilizator utilizator)
        {
            _repo.UpdateParola(utilizator);
        }

    }
}
