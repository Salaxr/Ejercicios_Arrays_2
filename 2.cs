using System;

class Ejercicio2
{
    static void Main()
    {
        string[] nombres = new string[5];
        string vocales = "aeiouáéíóúAEIOUÁÉÍÓÚ";
        int totalVocales = 0;

        Console.WriteLine("Ingrese 5 nombres:");
        for (int i = 0; i < 5; i++)
        {
            Console.Write($"Nombre {i + 1}: ");
            nombres[i] = Console.ReadLine();
        }

        foreach (string nombre in nombres)
        {
            foreach (char c in nombre)
            {
                if (vocales.Contains(c))
                    totalVocales++;
            }
        }

        Console.WriteLine($"El total de vocales en los nombres es: {totalVocales}");
    }
}
