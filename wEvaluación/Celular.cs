using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace wEvaluación
{
    public class Celular : Dispositivo
    {
        /// <summary>
        /// Aplica la tasa de mantenimiento en especifica para los equipos Celular aplicando la funcion de override el cual nos permite modificar la clase padre
        /// </summary>
        public override double CalcularMantenimiento()
        {
            return CostoBase * 0.10; //Valor calculo mantenimiento para Celular
        }
    }
}
