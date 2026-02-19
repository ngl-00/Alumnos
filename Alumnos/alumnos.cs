using System;
using System.Collections.Generic;
using System.Linq;

namespace TrabajoClase
{
    class Alumno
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
    }
}