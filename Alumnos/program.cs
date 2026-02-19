using TrabajoClase;

class Program
{
    static void Main(string[] args)
    {
        // Lista Alumnos
        List<Alumno> alumnos = new List<Alumno>()
            {
                new Alumno("Lena", "Oxton", new DateTime(2005, 5, 10), 85),        // Tracer
                new Alumno("Genji", "Shimada", new DateTime(2004, 8, 21), 90),      // Genji
                new Alumno("Hanzo", "Shimada", new DateTime(2005, 3, 15), 70),      // Hanzo
                new Alumno("Angela", "Ziegler", new DateTime(2006, 1, 5), 95),      // Mercy
                new Alumno("Gabriel", "Reyes", new DateTime(2004, 12, 11), 88),     // Reaper
                new Alumno("Amélie", "Lacroix", new DateTime(2005, 7, 30), 92),     // Widowmaker
                new Alumno("Akande", "Ogundimu", new DateTime(2006, 9, 9), 60),     // Doomfist
                new Alumno("Jack", "Morrison", new DateTime(2005, 11, 25), 75)      // Soldier: 76
            };

        // Filtro por apellido "Shimada"
        Console.WriteLine("Filtro por Apellido: Shimada");
        var filtroApellido = alumnos.Where(a => a.Apellido == "Shimada");
        foreach (var alumno in filtroApellido)
        {
            Console.WriteLine($"{alumno.Nombre} {alumno.Apellido} - Nota: {alumno.Nota}");
        }
        Console.WriteLine();

        // Filtro por fecha de nacimiento "2005"
        Console.WriteLine("Filtro por Fecha de Nacimiento: Año 2005");
        var filtroFecha = alumnos.Where(a => a.FechaNacimiento.Year == 2005);
        foreach (var alumno in filtroFecha)
        {
            Console.WriteLine($"{alumno.Nombre} {alumno.Apellido} - Nacimiento: {alumno.FechaNacimiento.ToShortDateString()}");
        }
        Console.WriteLine();

        // Filtro por nota ">=90"
        Console.WriteLine("Filtro por Nota >= 90");
        var filtroNota = alumnos.Where(a => a.Nota >= 90);
        foreach (var alumno in filtroNota)
        {
            Console.WriteLine($"{alumno.Nombre} {alumno.Apellido} - Nota: {alumno.Nota}");
        }
        Console.WriteLine();

        // Promedio general
        double promedio = alumnos.Average(a => a.Nota);
        Console.WriteLine($"Promedio general de la clase: {promedio}");

        Console.ReadLine();
    }
}