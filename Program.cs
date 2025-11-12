using System;
using System.Collections.Generic;

class Persona
{
    public int Id { get; set; }
    public string Nombre { get; set; }
    public string Telefono { get; set; }

    // Constructor de la clase Persona
    public Persona(int id, string nombre, string telefono)
    {
        Id = id;
        Nombre = nombre;
        Telefono = telefono;
    }
}

class Cita
{
    public int PersonalId { get; set; }
    public string Fecha { get; set; }
    public string Descripcion { get; set; }

    public Cita(int personalId, string fecha, string descripcion)
    {
        PersonalId = personalId;
        Fecha = fecha;
        Descripcion = descripcion;
    }
}

class Program
{
    static void Main()
    {
        List<Persona> personas = new List<Persona>();
        List<Cita> citas = new List<Cita>();
        bool continuar = true;

        while (continuar)
        {
            Console.WriteLine("\n=== MENÚ AGENDA PRO ===");
            Console.WriteLine("1. Registrar persona");
            Console.WriteLine("2. Listar personas");
            Console.WriteLine("3. Crear cita para una persona");
            Console.WriteLine("4. Listar citas por persona");
            Console.WriteLine("5. Mostrar todas las citas");
            Console.WriteLine("6. Salir");
            Console.Write("Seleccione una opción: ");
            string opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1":
                    RegistrarPersona(personas);
                    break;
                case "2":
                    ListarPersonas(personas);
                    break;
                case "3":
                    CrearCita(personas, citas);
                    break;
                case "4":
                    ListarCitasPorPersona(citas);
                    break;
                case "5":
                    MostrarTodasCitas(citas);
                    break;
                case "6":
                    continuar = false;
                    break;
                default:
                    Console.WriteLine("Opción inválida.");
                    break;
            }
        }
    }

    // Registrar nueva persona validando ID único
    static void RegistrarPersona(List<Persona> personas)
    {
        try
        {
            Console.Write("Ingrese ID de persona: ");
            int id = Convert.ToInt32(Console.ReadLine());

            if (personas.Exists(p => p.Id == id))
            {
                Console.WriteLine("Error: Ya existe una persona con ese ID.");
                return;
            }

            Console.Write("Ingrese nombre: ");
            string nombre = Console.ReadLine();

            Console.Write("Ingrese teléfono: ");
            string telefono = Console.ReadLine();

            personas.Add(new Persona(id, nombre, telefono));
            Console.WriteLine("Persona registrada correctamente.");
        }
        catch
        {
            Console.WriteLine("Error: El ID debe ser un número entero.");
        }
    }

    // Lista todas las personas
    static void ListarPersonas(List<Persona> personas)
    {
        Console.WriteLine("\nID | Nombre | Teléfono");
        foreach (var p in personas)
        {
            Console.WriteLine($"{p.Id} | {p.Nombre} | {p.Telefono}");
        }
    }

    // Crear una cita validando que exista la persona
    static void CrearCita(List<Persona> personas, List<Cita> citas)
    {
        try
        {
            Console.Write("Ingrese ID de la persona: ");
            int id = Convert.ToInt32(Console.ReadLine());

            if (!personas.Exists(p => p.Id == id))
            {
                Console.WriteLine("No existe una persona con ese ID.");
                return;
            }

            Console.Write("Ingrese fecha (ejemplo: 2025-11-12): ");
            string fecha = Console.ReadLine();

            Console.Write("Ingrese descripción de la cita: ");
            string desc = Console.ReadLine();

            citas.Add(new Cita(id, fecha, desc));
            Console.WriteLine("Cita registrada correctamente.");
        }
        catch
        {
            Console.WriteLine("Error al crear cita. Revise los datos.");
        }
    }

    // Listar citas por ID de persona
    static void ListarCitasPorPersona(List<Cita> citas)
    {
        Console.Write("Ingrese ID del personal: ");
        int id = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine($"Citas del ID {id}:");
        foreach (var c in citas)
        {
            if (c.PersonalId == id)
                Console.WriteLine($"{c.PersonalId} | {c.Fecha} | {c.Descripcion}");
        }
    }

    // Mostrar todas las citas registradas
    static void MostrarTodasCitas(List<Cita> citas)
    {
        Console.WriteLine("\nPersonalID | Fecha | Descripción");
        foreach (var c in citas)
        {
            Console.WriteLine($"{c.PersonalId} | {c.Fecha} | {c.Descripcion}");
        }
    }
}