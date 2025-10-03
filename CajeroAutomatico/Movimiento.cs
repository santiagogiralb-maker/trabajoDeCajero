using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CajeroAutomatico
{
    public class Movimiento
    {
        public string NumeroCuenta { get; set; }
        public string Tipo { get; set; }
        public double Monto { get; set; }
        public DateTime Fecha { get; set; }

        public Movimiento(string numeroCuenta, string tipo, double monto)
        {
            NumeroCuenta = numeroCuenta;
            Tipo = tipo;
            Monto = monto;
            Fecha = DateTime.Now;
        }

        public override string ToString()
        {
            return $"{NumeroCuenta},{Tipo},{Monto},{Fecha}";
        }
    }
}

