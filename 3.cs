using System;

class Ejercicio3
{
    static void Main()
    {
        int[] numeros = new int[12];

        Console.WriteLine("Ingrese 12 números enteros:");
        for (int i = 0; i < 12; i++)
        {
            Console.Write($"Número {i + 1}: ");
            numeros[i] = int.Parse(Console.ReadLine());
        }

        Console.Write("Ingrese el número a verificar: ");
        int buscar = int.Parse(Console.ReadLine());

        int contador = 0;
        foreach (int num in numeros)
        {
            if (num == buscar)
                contador++;
        }

        Console.WriteLine($"El número {buscar} aparece {contador} veces en el arreglo.");
    }
}
