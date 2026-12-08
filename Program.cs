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

static void ListarTareas(List<Tarea> tareas)
{
    Console.WriteLine("\n--- Lista de Tareas ---");
    if (tareas.Count == 0)
    {
        Console.WriteLine("No hay tareas registradas.");
        return;
    }

    int numero = 1;
    foreach (var t in tareas.OrderBy(t => t.Prioridad))
    {
        string estado = t.Completada ? "[Hecha]" : "[Pendiente]";
        Console.WriteLine($"{numero}. {estado} [Prioridad {t.Prioridad}] {t.Nombre}");
        numero++;
    }
}

class Tarea
{
    public string Nombre { get; set; } = string.Empty;
    public int Prioridad { get; set; }
    public bool Completada { get; set; }
}
