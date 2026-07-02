using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CalcularNomina1
{
    public class Nomina
    {
        private int diasLaborados;

        public int DiasLaborados { get; set; }
        //Método para calcular la nomina
        public int calcularnomina {  get; set; }

        
        public decimal CalcularNomina (int Diaslaborados, decimal ValorDia)
        {
            decimal TotalSalrio = Diaslaborados * ValorDia;
            return TotalSalrio;
        }
    }
}
