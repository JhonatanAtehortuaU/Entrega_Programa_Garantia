using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

// TODO: Analizar por qué el polimorfismo no funciona como se espera.

namespace wEvaluación
{
    /// <summary>
    /// Represensta los dispositivos de una forma generica con la cual todos los dispotivos van a partir cada una de las clases hijas
    /// </summary>
    public class Dispositivo
    {
        public string Nombre { get; set; }
        public double CostoBase { get; set; }

        public virtual double CalcularMantenimiento()
        {
            return CostoBase * 0.10;
        }
    }
}
