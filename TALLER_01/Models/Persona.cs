using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PyoyectoTest.Models
{
    public class Persona
    {
        public string Nombre { get; set; }
        public int Edad { get; set; }
        public string Nacionalidad { get; set; }
        public string Cedula { get; set; }

        public Persona(string nombre, int edad, string nacionalidad, string cedula)
        {
            this.Nombre = nombre;
            this.Edad = edad;
            this.Nacionalidad = nacionalidad;
            this.Cedula = cedula;
        }

    }
}