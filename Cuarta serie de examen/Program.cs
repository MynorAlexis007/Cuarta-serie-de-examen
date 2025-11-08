using System;

namespace MenuConFactorial
{
    class Program
    {
        static void Main(string[] args)
        {
            int opcion = 0;
            bool continuar = true;

            while (continuar)
            {
                Console.Clear();
                Console.WriteLine("===========================================");
                Console.WriteLine("         Examen final - 008 Algoritmos");
                Console.WriteLine("                  UMG 2025");
                Console.WriteLine("===========================================");
                Console.WriteLine("Bienvenido al sistema. Seleccione una opción:");
                Console.WriteLine("===========================================");
                Console.WriteLine("1. Mostrar nombre completo");
                Console.WriteLine("2. Mostrar carné");
                Console.WriteLine("3. Mostrar DPI");
                Console.WriteLine("4. Mostrar fecha de nacimiento");
                Console.WriteLine("5. Calcular factorial de un número");
                Console.WriteLine("6. Salir");

                Console.Write("Ingrese una opción (1-6): ");

                // Validación de entrada
                if (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    Console.WriteLine("Por favor, ingrese un número válido.");
                    Console.ReadKey();
                    continue;
                }

                Console.Clear();

                switch (opcion)
                {
                    case 1:
                        Console.WriteLine("Nombre completo: Mynor Alexis Martínez Avilés");
                        break;

                    case 2:
                        Console.WriteLine("Carné: 1790-25-8148");
                        break;

                    case 3:
                        Console.WriteLine("DPI: 3084 31820 0608");
                        break;

                    case 4:
                        Console.WriteLine("Fecha de nacimiento: 16/09/2006");
                        break;

                    case 5:
                        CalcularFactorial();
                        break;

                    case 6:
                        continuar = false;
                        Console.WriteLine("Saliendo del programa... ¡Hasta luego!");
                        break;

                    default:
                        Console.WriteLine("Opción no válida. Intente nuevamente.");
                        break;
                }

                if (continuar)
                {
                    Console.WriteLine("\n¿Desea realizar otra operación? (s/n): ");
                    string respuesta = Console.ReadLine().ToLower();

                    if (respuesta != "s")
                    {
                        continuar = false;
                        Console.WriteLine("Saliendo del programa... ¡Hasta luego!");
                    }
                }
            }
        }

        // Función recursiva para calcular el factorial
        static long Factorial(int n)
        {
            // Caso base
            if (n == 0 || n == 1)
                return 1;

            // Caso recursivo
            return n * Factorial(n - 1);
        }

        // Método para solicitar el número y mostrar el resultado
        static void CalcularFactorial()
        {
            Console.Write("Ingrese el número hasta el cual desea calcular el factorial: ");
            if (int.TryParse(Console.ReadLine(), out int numero) && numero >= 0)
            {
                long resultado = Factorial(numero);
                Console.WriteLine($"\nEl factorial de {numero} es: {resultado}");
            }
            else
            {
                Console.WriteLine("Entrada no válida. Debe ingresar un número entero positivo.");
            }
        }
    }
}
