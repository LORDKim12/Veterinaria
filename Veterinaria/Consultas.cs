using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Veterinaria
{
    public class Consultas
    {
        public string Paciente { get; set; }
        public DateTime Fecha { get; set; }
        public string especie { get; set; }
        public string raza { get; set; }
        public int edad { get; set; }


        public string Diagnostico { get; set; }
        public string Medicamento { get; set; }
        public string Dosis { get; set; }
        public string Duracion { get; set; }
        public string Estado { get; set; } = "Pendiente";
    }
}
