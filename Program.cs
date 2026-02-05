using System;

public class Program
{
    public static void Main(string[] args)
    {
        // Declarar tres números
        int num1 = 10;
        int num2 = 25;
        int num3 = 15;

        // Encontrar el número más grande
        int max = num1; // Asumir que num1 es el más grande inicialmente

        if (num2 > max)
        {
            max = num2; // Si num2 es mayor que max, actualizar max
        }

        if (num3 > max)
        {
            max = num3; // Si num3 es mayor que max, actualizar max
        }

        // Imprimir el resultado
        Console.WriteLine($"El número más grande entre {num1}, {num2} y {num3} es: {max}");

        // Verificar si el número más grande es par o impar
        if (max % 2 == 0)
        {
            Console.WriteLine($"El número {max} es par.");
        }
        else
        {
            Console.WriteLine($"El número {max} es impar.");
        }

        // También se puede usar Math.Max
        int maxUsingMath = Math.Max(num1, Math.Max(num2, num3));
        Console.WriteLine($"Usando Math.Max, el número más grande es: {maxUsingMath}");
    }
}
