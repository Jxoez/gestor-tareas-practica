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

static void AgregarTarea(List<Tarea> tareas)
{
    Console.Write("Nombre de la tarea: ");
    string nombre = (Console.ReadLine() ?? string.Empty).Trim();
    if (string.IsNullOrEmpty(nombre))
    {
        Console.WriteLine("El nombre de la tarea no puede estar vacío.");
        return;
    }

    Console.Write("Prioridad (1 = Alta, 2 = Media, 3 = Baja): ");
    if (!int.TryParse(Console.ReadLine(), out int prioridad) || prioridad < 1 || prioridad > 3)
    {
        Console.WriteLine("Prioridad inválida. Debe ingresar un número entre 1 y 3.");
        return;
    }

    tareas.Add(new Tarea { Nombre = nombre, Prioridad = prioridad, Completada = false });
    Console.WriteLine($"Tarea '{nombre}' con prioridad {prioridad} agregada correctamente.");
}

class Tarea
{
    public string Nombre { get; set; } = string.Empty;
    public int Prioridad { get; set; }
    public bool Completada { get; set; }
}
