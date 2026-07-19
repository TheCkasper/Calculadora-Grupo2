using System;

class Program
{
    static void Main()
    {
        while (true)
        {
            Console.WriteLine("Bienvenido a la Calculadora");
            Console.WriteLine("1. Suma");
            Console.WriteLine("2. Resta");
            Console.WriteLine("3. Multiplicación");
            Console.WriteLine("4. División");
            Console.Write("Seleccione una opción: ");

            string? entrada = Console.ReadLine();

            if (!int.TryParse(entrada, out int opcion))
            {
                Console.WriteLine("Opción inválida.");
                Console.WriteLine();
                continue;
            }

            switch (opcion)
            {
                case 1:
                    Console.WriteLine("Has seleccionado Suma.");
                    Suma();
                    break;
                case 2:
                    Console.WriteLine("Has seleccionado Resta.");
                    Console.WriteLine("=== RESTA ===");

                    Console.Write("Ingrese el primer número: ");
                    double num1 = double.Parse(Console.ReadLine());

                    Console.Write("Ingrese el segundo número: ");
                    double num2 = double.Parse(Console.ReadLine());

                    double resultado = num1 - num2;

                    Console.WriteLine($"Resultado: {num1} - {num2} = {resultado}");
                    break;

                case 3:
                    Console.WriteLine("Has seleccionado Multiplicación.");
                    Console.Write("Ingrese el primer número: ");
                    num1 = double.Parse(Console.ReadLine());

                    Console.Write("Ingrese el segundo número: ");
                    num2 = double.Parse(Console.ReadLine());
                   Console.WriteLine("Resultado: " + Multiplicar (num1, num2));
                   
                   break;
                case 4:
                    Console.WriteLine("Has seleccionado División.");
                    Console.Write("Ingrese el primer número: ");
                    num1 = double.Parse(Console.ReadLine());
                    
                    Console.Write("Ingrese el segundo número: ");
                    num2 = double.Parse(Console.ReadLine());
                   Console.WriteLine("Resultado: " + Dividir (num1, num2));
                   
                   break;
                default:
                    Console.WriteLine("Opción inválida.");
                    break;
            }

            Console.WriteLine();
            Console.Write("¿Desea salir? (s/n): ");
            string? respuesta = Console.ReadLine();

            if (respuesta != null && respuesta.Trim().ToLower() == "s")
            {
                break;
            }
        }
    }
    // Función de suma
    static void Suma()
{
    Console.Write("Ingrese el primer número: ");
    double num1 = Convert.ToDouble(Console.ReadLine());

    Console.Write("Ingrese el segundo número: ");
    double num2 = Convert.ToDouble(Console.ReadLine());

    double resultado = num1 + num2;

    Console.WriteLine("La suma es: " + resultado);
}
// Función de multiplicación
static double Multiplicar(double a, double b)
{
    return a * b;
}
// Función de división
static double Dividir(double a, double b)
{
    if (b == 0)
    {
        Console.WriteLine("Error: No se puede dividir entre cero.");
        return 0;
    }
    return a / b;
}
}