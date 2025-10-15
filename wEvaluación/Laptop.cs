using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace wEvaluación
{
    public class Laptop: Dispositivo
    {
        /// <summary>
        /// Aplica la tasa de mantenimiento en especifica para los equipos laptop aplicando la funcion de override el cual nos permite modificar la clase padre
        /// </summary>
        /// <returns></returns>
        public override double CalcularMantenimiento()
        {
            return CostoBase * 0.15;//Valor calculo mantenimiento para Laptop
        }
    }
}
