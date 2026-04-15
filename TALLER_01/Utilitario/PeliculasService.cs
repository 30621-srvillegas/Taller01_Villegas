using ProyectoTest;
using ProyectoTest.Models;
using PyoyectoTest;
using PyoyectoTest.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;


namespace PyoyectoTest.Services
{
    public class PeliculasService
    {
        // DATOS MIEMBRO

        //METODOS


        public List<Pelicula> obtenerPeliculas()
        {
            CategoriaServices servicioCategorias = new CategoriaServices();
            List<Categoria> listaCategorias = servicioCategorias.obtenerCategorias();

            DateTime fechaPelicula1 = new DateTime(2014, 11, 25);
            DateTime fechaPelicula2 = new DateTime(2016, 11, 26);
            DateTime fechaPelicula3 = new DateTime(2001, 11, 27);
            DateTime fechaPelicula4 = new DateTime(2022, 11, 11);
            // Actualiza las instancias para que incluyan los parametros que faltan de la clase pelicula
            Persona dir1 = new Persona("Christopher Nolan", 50, "EEUU", "123456789");
            Persona dir2 = new Persona("Andy Serkis", 55, "Canada", "987654321");

            Pelicula obj1 = new Pelicula("Interestelar", 120, fechaPelicula1, "EEUU", listaCategorias[0], dir1);
            Pelicula obj2 = new Pelicula("El Origen", 135, fechaPelicula2, "EEUU", listaCategorias[2], dir1);
            Pelicula obj3 = new Pelicula("Batman: Inicia", 145, fechaPelicula3, "EEUU", listaCategorias[2], dir1);
            Pelicula obj4 = new Pelicula("Venom 3", 120, fechaPelicula4, "Canada", listaCategorias[1], dir2);

            //Pelicula obj5 = new Pelicula(obj1);
            List<Pelicula> arregloPeliculas = new List<Pelicula> { obj1, obj2, obj3, obj4};
            
            
            
            return (arregloPeliculas);
        }


    }
}