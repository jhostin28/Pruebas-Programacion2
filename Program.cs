using System;
using System.Collections.Generic;
using System.Linq;
using System.Data.SqlClient;

public class Estudiante
{
    public int Id { get; set; }
    public string Nombre { get; set; }
    public int Edad { get; set; }
}

class Program
{
    static void Main()
    {
        Parte1_Numeros();
        Console.WriteLine("\n--- Parte 2: Consultas sobre Estudiantes ---\n");
        Parte2_Estudiantes();
        Console.WriteLine("\n--- Parte 3: Consultas desde SQL Server usando LINQ ---\n");
        Parte3_LinqDesdeSql();
        Console.WriteLine("\nFin. Presiona una tecla para salir...");
        Console.ReadKey();
    }

    // ============================
    // PARTE 1
    // ============================
    static void Parte1_Numeros()
    {
        Console.WriteLine("--- Parte 1: LINQ sobre lista de números ---");
        List<int> numeros = new() { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

        var pares = from n in numeros
                    where n % 2 == 0
                    select n;

        Console.WriteLine("Números pares:");
        foreach (var n in pares) Console.WriteLine(n);

        var mayoresQue5 = numeros.Where(n => n > 5).OrderBy(n => n);
        Console.WriteLine("\nNúmeros mayores que 5:");
        foreach (var n in mayoresQue5) Console.WriteLine(n);
    }

    // ============================
    // PARTE 2
    // ============================
    static void Parte2_Estudiantes()
    {
        List<Estudiante> estudiantes = new()
        {
            new Estudiante { Id = 1, Nombre = "Ana", Edad = 20 },
            new Estudiante { Id = 2, Nombre = "Carlos", Edad = 22 },
            new Estudiante { Id = 3, Nombre = "Juan", Edad = 19 },
            new Estudiante { Id = 4, Nombre = "Maria", Edad = 21 }
        };

        var mayoresDe20 = estudiantes.Where(e => e.Edad > 20);
        Console.WriteLine("Estudiantes mayores de 20:");
        foreach (var e in mayoresDe20) Console.WriteLine($"{e.Nombre} ({e.Edad})");

        var ordenados = estudiantes.OrderBy(e => e.Nombre);
        Console.WriteLine("\nEstudiantes ordenados por nombre:");
        foreach (var e in ordenados) Console.WriteLine(e.Nombre);

        var nombres = estudiantes.Select(e => e.Nombre);
        Console.WriteLine("\nNombres de los estudiantes:");
        foreach (var n in nombres) Console.WriteLine(n);
    }

    // ============================
    // PARTE 3 (SQL SERVER + LINQ)
    // ============================
    static void Parte3_LinqDesdeSql()
    {
        Console.WriteLine("--- Parte 3: Cargar datos desde SQL Server y aplicar LINQ ---");

        string connectionString = @"Server=RAPOSO\MSSQLSERVER12;Database=EscuelaDB;Integrated Security=True;";


        List<Estudiante> lista = new();

        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            conn.Open();

            string query = "SELECT Id, Nombre, Edad FROM Estudiantes";

            using (SqlCommand cmd = new SqlCommand(query, conn))
            using (SqlDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    lista.Add(new Estudiante
                    {
                        Id = reader.GetInt32(0),
                        Nombre = reader.GetString(1),
                        Edad = reader.GetInt32(2)
                    });
                }
            }
        }

        Console.WriteLine("\nDatos cargados desde SQL:");
        foreach (var est in lista)
            Console.WriteLine($"{est.Id} - {est.Nombre} ({est.Edad})");

        var mayoresDe20 = lista.Where(e => e.Edad > 20);

        Console.WriteLine("\nEstudiantes mayores de 20 (LINQ):");
        foreach (var e in mayoresDe20)
            Console.WriteLine(e.Nombre);
    }
}
