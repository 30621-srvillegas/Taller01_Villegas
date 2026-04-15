using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoTest.Models
{
    public class Categoria
    {
        public int id { get; set; }
        public string descripcion { get; set; }

        /* REQURIMIENTOS:
           A) Aumentar en la clase PELICULA:
              public CATEGORIA Tipo_Categoria
              public PERSONA Director
        
        
           B) La clase PERSONA:
           - Tiene los siguientes datos miembro:
                string nombre, 
                int edad, 
                string nacionalidad, 
                string cedula
            - Constructor:
               public PERSONA (string nombre, int edad, string nacionalidad, string cedula)
        

          ENUNCIADO:
          1) Se solicita listar las pelìculas con su respectiva categorìa (en un mismo proyecto)
          usando LISTAS (mínimo 4 elementos). Para lo cual, se debe utilizar las 
          clases de la carpeta  Utilitarios => PelìculaService y CategorìaService.

          2) En el NavBar existen 2 links que se visualizan cuando un usuario esta AUTENTIFICADO:
             2.1 Al dar click en Peliculas se visualiza en una tabla la lista de peliculas
              incluido los datos del Director de esa pelicula.
              (El nombre del director invoca a un MODAL de BootStrap donde se visualiza toda la 
               informacion del Director).
             2.2 Al dar click en Categorias se visualiza en una tabla solo el nombre de la pelicula
              incluido los datos de la CATEGORIA de esa pelicula.

        */

        public Categoria(int id, string descripcion)
        {
            this.id = id;
            this.descripcion = descripcion;
        }

        public Categoria(Categoria obj)
        {
            this.id = obj.id;
            this.descripcion = obj.descripcion;
        }
    }

}
