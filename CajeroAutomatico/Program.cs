using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CajeroAutomatico
{
    class Program
    {
        static void Main(string[] args)
        {
            Cajero cajero = new Cajero();

            Console.WriteLine("=== CAJERO AUTOMÁTICO ===");
            Console.Write("Ingrese número de cuenta: ");
            string cuenta = Console.ReadLine();
            Console.Write("Ingrese PIN: ");
            string pin = Console.ReadLine();

            Usuario usuario = cajero.Login(cuenta, pin);

            if (usuario == null)
            {
                Console.WriteLine("Datos incorrectos. Fin del programa.");
                return;
            }

            int opcion = 0;
            do
            {
                Console.WriteLine("\n--- MENÚ ---");
                Console.WriteLine("1. Depósito");
                Console.WriteLine("2. Retiro");
                Console.WriteLine("3. Consulta de Saldo");
                Console.WriteLine("4. Últimos 5 movimientos");
                Console.WriteLine("5. Cambio de Clave");
                Console.WriteLine("6. Salir");
                Console.Write("Seleccione una opción: ");
                opcion = int.Parse(Console.ReadLine());

                switch (opcion)
                {
                    case 1:
                        Console.Write("Monto a depositar: ");
                        double deposito = double.Parse(Console.ReadLine());
                        cajero.Depositar(usuario, deposito);
                        Console.WriteLine("Depósito realizado.");
                        break;
                    case 2:
                        Console.Write("Monto a retirar: ");
                        double retiro = double.Parse(Console.ReadLine());
                        if (cajero.Retirar(usuario, retiro))
                            Console.WriteLine("Retiro realizado.");
                        else
                            Console.WriteLine("Fondos insuficientes.");
                        break;
                    case 3:
                        double saldo = cajero.ConsultarSaldo(usuario);
                        Console.WriteLine($"Su saldo es: {saldo}");
                        break;
                    case 4:
                        Console.WriteLine("Últimos 5 movimientos:");
                        foreach (var m in cajero.UltimosMovimientos(usuario))
                        {
                            Console.WriteLine($"{m.Fecha} - {m.Tipo} - {m.Monto}");
                        }
                        break;
                    case 5:
                        Console.Write("Ingrese nueva clave: ");
                        string nuevaClave = Console.ReadLine();
                        cajero.CambiarClave(usuario, nuevaClave);
                        Console.WriteLine("Clave cambiada con éxito.");
                        break;
                    case 6:
                        Console.WriteLine("Gracias por usar el cajero.");
                        break;
                    default:
                        Console.WriteLine("Opción inválida.");
                        break;
                }
            } while (opcion != 6);
        }
    }
}