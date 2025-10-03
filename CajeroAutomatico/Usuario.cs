using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CajeroAutomatico
{
    public class Usuario
    {
        public string NumeroCuenta { get; set; }
        public string Pin { get; set; }
        public double Saldo { get; set; }
        public List<Movimiento> Movimientos { get; set; } = new List<Movimiento>();

        public Usuario(string numeroCuenta, string pin, double saldo)
        {
            NumeroCuenta = numeroCuenta;
            Pin = pin;
            Saldo = saldo;
        }

        public override string ToString()
        {
            return $"{NumeroCuenta},{Pin},{Saldo}";
        }
    }
}