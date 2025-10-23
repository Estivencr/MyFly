using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyFly.Models
{
    
    public class FilaAsientos
    {
        public int NumeroFila { get; set; }
        public List<Asiento> Asientos { get; set; }

        public FilaAsientos()
        {
            Asientos = new List<Asiento>();
        }
    }
}
