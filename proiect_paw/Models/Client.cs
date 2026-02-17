using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace proiect_paw.Models
{
    public class Client
    {
        public Guid Id { get; set; }
        public string nume { get; set; }
        public string prenume { get; set; }
        public string email { get; set; }
        public string telefon { get; set; }
        public string tipAbonament { get; set; }

      
    }
}
