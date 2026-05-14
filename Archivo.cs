using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LP12026Clase07
{
    public class Archivo
    {
        public string Nombre { get; set; }
        public long Tamanio { get; set; }
        public string Ruta { get; set; }
        public string VPath { get; set; }
        public Archivo(string nombre, long tamanio, string ruta, string vPath)
        {
            Nombre = nombre;
            Tamanio = tamanio;
            Ruta = ruta;
            VPath = vPath;
        }
    }
}