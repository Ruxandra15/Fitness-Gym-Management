using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace proiect_paw.Models
{
    public class Rezervare
    {
        public Guid Id { get; set; }  
        public DateTime Data { get; set; }
        public TimeSpan Ora { get; set; }
        public Guid ClientId { get; set; }  
        public Guid InstructorId { get; set; }
        public string NumeAntrenor{ get; set; }
    }
}
