using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using ProyectoTest.Models;

namespace ProyectoTest
{
    public class CategoriaServices
    {
        public List<Categoria> obtenerCategorias()
        {

            Categoria objC1 = new Categoria(1, "Terror");
            Categoria objC2 = new Categoria(2, "Comedia");
            Categoria objC3 = new Categoria(3, "Accion");

            List<Categoria> arregloCategorias = new List<Categoria> { objC1, objC2, objC3 };
            return (arregloCategorias);
        }


    }

}