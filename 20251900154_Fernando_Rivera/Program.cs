namespace Program
{
    class Program
    {
        static void Main(string[] args)
        {
            List<Alumno> alumnos = new List<Alumno>
            {
                new Alumno("Ivan", "Ernesto", new DateTime(2006, 3, 15), 85),
                new Alumno("Yafet", "Flores", new DateTime(2007, 7, 22), 90),
                new Alumno("Cristian", "Medina", new DateTime(2006, 11, 10), 78),
                new Alumno("Angel", "Fabricio", new DateTime(2007, 1, 5), 88),
                new Alumno("Edman", "Rivera", new DateTime(2006, 6, 30), 92),
                new Alumno("Fernando", "Rivera", new DateTime(2007, 9, 18), 75),
                new Alumno("Angel", "Flores", new DateTime(2006, 12, 2), 95),
                new Alumno("André", "Ponce", new DateTime(2007, 4, 25), 80)
            };

            // por apellido
            var filtroApellido = alumnos.Where(a => a.Apellido == "Rivera");
            Console.WriteLine("Filtro por apellido Rivera:");
            foreach (var alumno in filtroApellido)
                Console.WriteLine(alumno);

            Console.WriteLine(); // newline


            DateTime fechaFiltro = new DateTime(2006, 12, 2);
            var filtroFecha = alumnos.Where(a => a.FechaNacimiento == fechaFiltro);
            Console.WriteLine("Filtro por fecha 02/12/2006:");
            foreach (var alumno in filtroFecha)
                Console.WriteLine(alumno);

            Console.WriteLine();// newline

            // por nota
            var filtroNota = alumnos.Where(a => a.Nota == 90);
            Console.WriteLine("Filtro por nota 90:");
            foreach (var alumno in filtroNota)
                Console.WriteLine(alumno);

            Console.WriteLine(); // newline

            // promedio
            double promedio = alumnos.Average(a => a.Nota);
            Console.WriteLine($"Promedio total del aula: {promedio}");
        }
    }
}