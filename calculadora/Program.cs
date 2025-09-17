using System;
using System.Collections.Generic;

namespace Calculadora
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("inicio de calculadora");

            int numeroA = Convert.ToInt32(Console.ReadLine());

            string operacion = Console.ReadLine();

            int numeroB = Convert.ToInt32(Console.ReadLine());


            if (operacion == "+")
            {
                Console.WriteLine("El resultado es: " + Calculadora.Sumar(numeroA, numeroB));
            }
            else if (operacion == "-")
            {
                Console.WriteLine("El resultado es: " + Calculadora.Restar(numeroA, numeroB));
            }
            else if (operacion == "*")
            {
                Console.WriteLine("El resultado es: " + Calculadora.Multiplicar(numeroA, numeroB));
            }
            else if (operacion == "/")
            {
                Console.WriteLine("El resultado es: " + Calculadora.Dividir(numeroA, numeroB));
            }
            else
            {
                Console.WriteLine("Operacion no valida");
            }

        }
    }
    static class Calculadora
    {
        public static int Sumar(int a, int b)
        {
            return a + b;
        }
        public static int Restar(int a, int b)
        {
            return a - b;
        }
        public static int Multiplicar(int a, int b)
        {
            return a * b;
        }
        public static int Dividir(int a, int b)
        {
            return a / b;
        }
    }
}
