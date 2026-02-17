using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace proiect_paw.Models
{
    public class Antrenor
    {
        public Guid Id { get; set; }
        public string Nume { get; set; }
        public string Prenume { get; set; }
        public string Specializare { get; set; }
        public int Varsta { get; set; }
        public string Email { get; set; }  
        public string Telefon { get; set; }
    }
}
