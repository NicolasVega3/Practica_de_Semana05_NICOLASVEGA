using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practicasemana_05_nicolasvega
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ejer2();
            Console.ReadKey();
        }
        static void ejer1()
        {
            //Variables
            string tipo_de_persona;
            double descuento_1 = 0, descuento_2 = 0, precio_producto = 0, precio_final = 0, descuento_1_apli, descuento_2_apli;

            //Toma datos
            Console.Write("Ingrese el precio del producto: ");
            precio_producto = double.Parse(Console.ReadLine());
            Console.Write("Ingrese que codigo de descuento tiene: ");
            Console.Write("\nEstudiante");
            Console.Write("\nEmpleado");
            Console.WriteLine("\nCliente frecuente");
            tipo_de_persona = Console.ReadLine();

            //Proceso
            switch (tipo_de_persona.ToLower())
            {
                case "estudiante":
                    descuento_1 = 0.1;
                    break;
                case "empleado":
                    descuento_1 = 0.15;
                    break;
                case "cliente frecuente":
                    descuento_1 = 0.2;
                    break;
                default:
                    Console.WriteLine("Tipo de persona no valida");
                    break;
            }
            if (precio_producto > 500)
            {
                descuento_2 = 0.05;
            }
            else
            {
                descuento_2 = 0;
            }
            descuento_1_apli = precio_producto - (precio_producto * descuento_1);
            descuento_2_apli = descuento_1_apli - (descuento_1_apli * descuento_2);
            precio_final = descuento_2_apli;

            //Salida
            Console.WriteLine("\nEl precio final del producto es: " + precio_final.ToString("N2"));
            Console.Read();
        }
        static void ejer2()
        {
            int nota;
            string tip_estudiante, tipo_estudiante;

            Console.Write("Ingrese la nota del estudiante(0 - 20): ");
            nota = int.Parse(Console.ReadLine());

            switch (nota)
            {
                case int n when (n >= 0 && n <= 10):
                    tip_estudiante = "Desaprobado";
                    break;
                case int n when (n >= 11 && n <= 13):
                    tip_estudiante = "Regular";
                    break;
                case int n when (n >= 14 && n <= 17):
                    tip_estudiante = "Bueno";
                    break;
                case int n when (n >= 18 && n <= 20):
                    tip_estudiante = "Excelente";
                    break;
                default:
                    tip_estudiante = "Nota no valida";
                    break;
            }
            if (nota >= 14 && nota <= 20) 
            {
                tipo_estudiante = "Tiene un buen desempeño";
            }
            else
            {
                tipo_estudiante = "Necesita reforzar";
            }
            Console.Write("\nLa nota del estudiante es: " + nota);
            Console.Write("\nEl estudiante: " + tipo_estudiante);
            Console.Write("\nEl estudiante es: " + tip_estudiante);
            Console.Read();
        }
    }
}
