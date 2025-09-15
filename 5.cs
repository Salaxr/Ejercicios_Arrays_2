using System;

class Ejercicio5
{
    static void Main()
    {
        int[] calificaciones = new int[7];

        Console.WriteLine("Ingrese las calificaciones de 7 estudiantes:");
        for (int i = 0; i < 7; i++)
        {
            Console.Write($"Calificación {i + 1}: ");
            calificaciones[i] = int.Parse(Console.ReadLine());
        }

        Array.Sort(calificaciones);

        Console.WriteLine("\nCalificaciones ordenadas (menor a mayor):");
        foreach (int c in calificaciones)
        {
            Console.Write(c + " ");
        }
        Console.WriteLine();
    }
}
