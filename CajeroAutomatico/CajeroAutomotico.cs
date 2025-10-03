using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace CajeroAutomatico
{
    public class Cajero
    {
        private List<Usuario> usuarios = new List<Usuario>();
        private List<Movimiento> movimientos = new List<Movimiento>();
        private string archivoUsuarios = "usuarios.txt";
        private string archivoMovimientos = "movimientos.txt";

        public Cajero()
        {
            CargarUsuarios();
            CargarMovimientos();
        }

        private void CargarUsuarios()
        {
            if (File.Exists(archivoUsuarios))
            {
                foreach (var linea in File.ReadAllLines(archivoUsuarios))
                {
                    var datos = linea.Split(',');
                    if (datos.Length == 3)
                    {
                        string cuenta = datos[0];
                        string pin = datos[1];
                        double saldo = double.Parse(datos[2]);
                        usuarios.Add(new Usuario(cuenta, pin, saldo));
                    }
                }
            }
            else
            {
                
                usuarios.Add(new Usuario("1001", "1234", 1000));
                usuarios.Add(new Usuario("1002", "5678", 2000));
                GuardarUsuarios();
            }
        }

       
        public void GuardarUsuarios()
        {
            List<string> lineas = new List<string>();
            foreach (var u in usuarios)
            {
                lineas.Add(u.ToString());
            }
            File.WriteAllLines(archivoUsuarios, lineas);
        }

       
        private void CargarMovimientos()
        {
            if (File.Exists(archivoMovimientos))
            {
                foreach (var linea in File.ReadAllLines(archivoMovimientos))
                {
                    var datos = linea.Split(',');
                    if (datos.Length == 4)
                    {
                        string cuenta = datos[0];
                        string tipo = datos[1];
                        double monto = double.Parse(datos[2]);
                        DateTime fecha = DateTime.Parse(datos[3]);
                        movimientos.Add(new Movimiento(cuenta, tipo, monto) { Fecha = fecha });
                    }
                }
            }
        }

    
        private void GuardarMovimientos()
        {
            List<string> lineas = new List<string>();
            foreach (var m in movimientos)
            {
                lineas.Add(m.ToString());
            }
            File.WriteAllLines(archivoMovimientos, lineas);
        }

     
        public Usuario Login(string cuenta, string pin)
        {
            foreach (var u in usuarios)
            {
                if (u.NumeroCuenta == cuenta && u.Pin == pin)
                {
                    return u;
                }
            }
            return null;
        }

        public void Depositar(Usuario u, double monto)
        {
            u.Saldo += monto;
            movimientos.Add(new Movimiento(u.NumeroCuenta, "Depósito", monto));
            GuardarUsuarios();
            GuardarMovimientos();
        }

        public bool Retirar(Usuario u, double monto)
        {
            if (u.Saldo >= monto)
            {
                u.Saldo -= monto;
                movimientos.Add(new Movimiento(u.NumeroCuenta, "Retiro", monto));
                GuardarUsuarios();
                GuardarMovimientos();
                return true;
            }
            return false;
        }

        public double ConsultarSaldo(Usuario u)
        {
            movimientos.Add(new Movimiento(u.NumeroCuenta, "Consulta Saldo", 0));
            GuardarMovimientos();
            return u.Saldo;
        }

        public List<Movimiento> UltimosMovimientos(Usuario u)
        {
            return movimientos.Where(m => m.NumeroCuenta == u.NumeroCuenta)
                              .OrderByDescending(m => m.Fecha)
                              .Take(5)
                              .ToList();
        }

        public void CambiarClave(Usuario u, string nuevoPin)
        {
            u.Pin = nuevoPin;
            GuardarUsuarios();
        }
    }
}
