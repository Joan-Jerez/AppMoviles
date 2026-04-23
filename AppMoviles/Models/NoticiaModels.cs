using System;
using System.Collections.Generic;

namespace AppMoviles.Models
{
    public class Noticia
    {
        public int Id { get; set; }
        public string Titulo { get; set; }
        public string Resumen { get; set; }
        public string ImagenUrl { get; set; }
        public string Fecha { get; set; }
        public string Fuente { get; set; }
        public string Link { get; set; }
    }

    public class NoticiaDetalle
    {
        public int Id { get; set; }
        public string Titulo { get; set; }
        public string Resumen { get; set; }
        public string Contenido { get; set; }
        public string ImagenUrl { get; set; }
        public string Fecha { get; set; }
        public string Fuente { get; set; }
        public string Link { get; set; }
    }

    public class NoticiasResponse
    {
        public bool Success { get; set; }
        public List<Noticia> Data { get; set; }
        public string Message { get; set; }
    }

    public class NoticiaDetalleResponse
    {
        public bool Success { get; set; }
        public NoticiaDetalle Data { get; set; }
        public string Message { get; set; }
    }
}