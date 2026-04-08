using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace REGISTRO_UPN
{
    public class Nodo
    {
        public string Codigo { get; set; }
        public string Nombres { get; set; }
        public string Correo { get; set; }
        public int Edad { get; set; }

        public double[,] notas = new double[3, 3];
        public Nodo siguiente { get; set; }
    }
}
