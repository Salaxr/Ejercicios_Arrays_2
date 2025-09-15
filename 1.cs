using System;

class Ejercicio1
{
    static void Main()
    {
        int[] numeros = new int[10];
        int suma = 0;

        Console.WriteLine("Ingrese 10 números enteros:");
        for (int i = 0; i < 10; i++)
        {
            Console.Write($"Número {i + 1}: ");
            numeros[i] = int.Parse(Console.ReadLine());
            if (numeros[i] % 2 == 0)
                suma += numeros[i];
        }

        Console.WriteLine($"La suma de los números pares es: {suma}");
    }
}
