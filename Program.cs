using System;

namespace MenuConFactorial
{
    class Program
    {
        static void Main(string[] args)
        {
            int opcion;

            do
            {
                Console.Clear();
                Console.WriteLine("========== MENÚ PRINCIPAL DEL EXAMEN FINAL ==========");
                Console.WriteLine("1. Mostrar Nombre Completo");
                Console.WriteLine("2. Mostrar Carné");
                Console.WriteLine("3. Mostrar DPI");
                Console.WriteLine("4. Mostrar Fecha de Nacimiento");
                Console.WriteLine("5. Calcular Factorial (Recursivo)");
                Console.WriteLine("6. Salir");
                Console.Write("Seleccione una opción (1-6): ");

                if (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    Console.WriteLine("\n Opción inválida. Presione una tecla para continuar...");
                    Console.ReadKey();
                    continue;
                }

                Console.Clear();

                switch (opcion)
                {
                    case 1:
                        Console.WriteLine(" Nombre Completo:Douglas Alejandro Alfaro Morales ");
                        break;

                    case 2:
                        Console.WriteLine(" Carné: 1790-25-11269");
                        break;

                    case 3:
                        Console.WriteLine("DPI: 3020 78398 0101 ");
                        break;

                    case 4:
                        Console.WriteLine("Fecha de Nacimiento: 22 de marzo del 2007");
                        break;

                    case 5:
                        Console.Write("Ingrese un número para calcular su factorial: ");
                        int n;
                        if (int.TryParse(Console.ReadLine(), out n) && n >= 0)
                        {
                            long resultado = Factorial(n);
                            Console.WriteLine($"\n El factorial de {n} es: {resultado}");
                        }
                        else
                        {
                            Console.WriteLine(" Por favor, ingrese un número entero no negativo.");
                        }
                        break;

                    case 6:
                        Console.WriteLine("Saliendo del programa... ¡Hasta luego!");
                        break;

                    default:
                        Console.WriteLine(" Opción no válida. Intente de nuevo.");
                        break;
                }

                Console.WriteLine("\nPresione una tecla para continuar...");
                Console.ReadKey();

            } while (opcion != 6);
        }

        // Función recursiva para calcular el factorial
        static long Factorial(int n)
        {
            if (n == 0 || n == 1)
                return 1;
            else
                return n * Factorial(n - 1);
        }
    }
}