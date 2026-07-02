using System;
using System.Collections.Generic;
using System.Text;

namespace CalcularNomina1
{
    public class Class1
    {
        private int diaslaborados {  get; set; }
        //Metodo para calcular la nomina
        public decimal calcularNomina (int diaslaborados,decimal valordia)
        { decimal totalSalario = diaslaborados * valordia; return totalSalario;  }
    }
}
