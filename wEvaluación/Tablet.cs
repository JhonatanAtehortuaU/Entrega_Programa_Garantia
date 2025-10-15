using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace wEvaluación
{
    public class Tablet: Dispositivo
    {
        /// <summary>
        /// Sobreescribe la implementacion base con la cual se va tomar la tasa del mantenimiento del dispositivo
        /// </summary>
        /// <returns></returns>
        public override double CalcularMantenimiento()
        {
            return CostoBase * 0.5; //Valor calculo mantenimiento para Tablet
        }

    }
}
