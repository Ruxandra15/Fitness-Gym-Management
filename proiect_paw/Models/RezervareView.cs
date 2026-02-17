using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace proiect_paw.Models
{
    public class RezervareView
    {
        public DateTime Data { get; set; }
        public TimeSpan Ora { get; set; }
        public string NumeClient { get; set; }
        public string NumeAntrenor { get; set; }

    }
}
