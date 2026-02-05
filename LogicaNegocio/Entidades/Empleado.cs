using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocio.Entidades
{
    public class Empleado
    {
        public int Id { get; set; }
        public Cargo Cargo { get; set; }
        public string Foto { get; set; }
        public DateTime FechaIngreso { get; set; }
        public decimal Salario { get; set; }
        public decimal BonoPorcentaje { get; set; }
    }
}
