using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LP12026Clase07
{
    public class DtoArchivo
    {
        public string Nombre { get; set; }
        public long Tamanio { get; set; }
        public string Ruta { get; set; }
        public string VPath { get; set; }
        public string Extension { get; set; }
        public DtoArchivo(string nombre, long tamanio, string ruta, string vPath, string extension)
        {
            Nombre = nombre;
            Tamanio = tamanio;
            Ruta = ruta;
            VPath = vPath;
            Extension = extension;
        }
    }
}