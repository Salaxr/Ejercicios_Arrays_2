using System;

class Ejercicio4
{
    static void Main()
    {
        int[] original = new int[6];
        int[] copia = new int[6];

        Console.WriteLine("Ingrese 6 números:");
        for (int i = 0; i < 6; i++)
        {
            Console.Write($"Número {i + 1}: ");
            original[i] = int.Parse(Console.ReadLine());
        }

        // Copiar arreglo
        for (int i = 0; i < 6; i++)
        {
            copia[i] = original[i];
        }

        Console.WriteLine("\nArreglo original: " + string.Join(", ", original));
        Console.WriteLine("Arreglo copiado: " + string.Join(", ", copia));
    }
}
