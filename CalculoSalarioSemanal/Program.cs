using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CalculoSalarioSemanal
{
    internal static class Program
    {
        /// <summary>
        /// Punto de entrada principal para la aplicación.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // Declaración de variables
            double costoHora;
            double horasTrabajadas;
            double totalDevengado;

            // Solicitar datos al usuario
            Console.Write("Ingrese el costo por hora trabajada: ");
            costoHora = Convert.ToDouble(Console.ReadLine());

            Console.Write("Ingrese la cantidad de horas trabajadas en la semana: ");
            horasTrabajadas = Convert.ToDouble(Console.ReadLine());

            // Calcular el salario
            totalDevengado = costoHora * horasTrabajadas;

            // Mostrar el resultado
            Console.WriteLine("El salario semanal total devengado es: L. " + totalDevengado.ToString("F2"));

            // Esperar que el usuario presione una tecla para salir
            Console.WriteLine("\nPresione cualquier tecla para salir...");
            Console.ReadKey();
        }
    }
}
