var tareas = new List<Tarea>();
bool salir = false;

while (!salir)
{
    Console.WriteLine("\n=== GESTOR DE TAREAS ===");
    Console.WriteLine("1. Agregar tarea");
    Console.WriteLine("2. Listar tareas");
    Console.WriteLine("3. Marcar tarea como hecha");
    Console.WriteLine("4. Eliminar tarea");
    Console.WriteLine("5. Salir");
    Console.Write("Seleccione una opción: ");

    string? opcion = Console.ReadLine();

    switch (opcion)
    {
        case "1":
            Console.WriteLine("Opción 1: pendiente de implementar.");
            break;
        case "2":
            Console.WriteLine("Opción 2: pendiente de implementar.");
            break;
        case "3":
            Console.WriteLine("Opción 3: pendiente de implementar.");
            break;
        case "4":
            Console.WriteLine("Opción 4: pendiente de implementar.");
            break;
        case "5":
            salir = true;
            Console.WriteLine("Saliendo del gestor de tareas...");
            break;
        default:
            Console.WriteLine("Opción no válida. Intente de nuevo.");
            break;
    }
}

static void MarcarComoHecha(List<Tarea> tareas)
{
    var ordenadas = tareas.OrderBy(t => t.Prioridad).ToList();
    for (int i = 0; i < ordenadas.Count; i++)
    {
        Console.WriteLine($"{i + 1}. {ordenadas[i].Nombre}");
    }

    Console.Write("Número de tarea a marcar como hecha: ");
    int.TryParse(Console.ReadLine(), out int indice);
    ordenadas[indice - 1].Completada = true;
    Console.WriteLine("Tarea marcada como completada.");
}

class Tarea
{
    public string Nombre { get; set; } = string.Empty;
    public int Prioridad { get; set; }
    public bool Completada { get; set; }
}
