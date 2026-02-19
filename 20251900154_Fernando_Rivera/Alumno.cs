using System;

namespace Program
{
    public class Alumno
    {
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public double Nota { get; set; }

        public Alumno(string nombre, string apellido, DateTime fechaNacimiento, double nota)
        {
            Nombre = nombre;
            Apellido = apellido;
            FechaNacimiento = fechaNacimiento;
            Nota = nota;
        }

        public override string ToString()
        {
            return $"{Nombre} {Apellido}, Nació en: {FechaNacimiento.ToShortDateString()} y su nota es de: {Nota}";
        }
    }
}