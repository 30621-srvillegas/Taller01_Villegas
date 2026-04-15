using ProyectoTest.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI.WebControls.WebParts;

namespace PyoyectoTest.Models
{
    public class Pelicula
    {
        public string Titulo { get; set; }
        public int Duracion { get; set; }  //minutos
        public DateTime Publicacion { get; set; }
        public string Pais { get; set; }
        public Categoria Tipo_Categoria { get; set; }
        public Persona Director { get; set; }

        //CONSTRUCTOR
        public Pelicula(string titulo, int duracion, DateTime publicacion, string pais, Categoria tipo_Categoria, Persona director)
        {
            this.Titulo = titulo;
            this.Duracion = duracion;
            this.Publicacion = publicacion;
            this.Pais = pais;
            this.Tipo_Categoria = tipo_Categoria;
            this.Director = director;
        }

        //CONSTRUCTOR COPIA COMPLETO
        public Pelicula(Pelicula obj)
        {
            this.Titulo = obj.Titulo;
            this.Duracion = obj.Duracion;
            this.Publicacion = obj.Publicacion;
            this.Pais = obj.Pais;
            this.Tipo_Categoria = obj.Tipo_Categoria;
            this.Director = obj.Director;
        }

    }
}