using System;
using System.Collections.Generic;
using System.Linq;
using TallerLINQ;

class Program
{
    static void Main()
    {
        // Lista simple de números
        List<int> numeros = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
        var numerosPares = from numero in numeros
                           where numero % 2 == 0
                           select numero;
        Console.WriteLine("Números Pares:");
        foreach (var n in numerosPares) Console.WriteLine(n);

        // Lista de Estudiantes
        List<Estudiante> estudiantes = new List<Estudiante>
        {
            new Estudiante { Id = 1, Nombre = "Ana", Edad = 20 },
            new Estudiante { Id = 2, Nombre = "Carlos", Edad = 22 },
            new Estudiante { Id = 3, Nombre = "Juan", Edad = 19 },
            new Estudiante { Id = 4, Nombre = "Maria", Edad = 21 }
        };

        



        using var db = new EscuelaContext();

        // Consulta: Estudiantes mayores de 20
        var mayores = db.Estudiantes
                        .Where(e => e.Edad > 20)
                        .ToList();

        Console.WriteLine("Estudiantes mayores de 20:");
        foreach (var e in mayores)
        {
            Console.WriteLine(e.Nombre);
        }

        // Ordenamiento
        var ordenados = db.Estudiantes
                          .OrderBy(e => e.Nombre)
                          .ToList();

        Console.WriteLine("\nEstudiantes ordenados por nombre:");
        foreach (var e in ordenados)
        {
            Console.WriteLine(e.Nombre);
        }

        // Proyección
        var nombres = db.Estudiantes
                        .Select(e => e.Nombre)
                        .ToList();

        Console.WriteLine("\nNombres:");
        foreach (var n in nombres)
        {
            Console.WriteLine(n);
        }
    }
}