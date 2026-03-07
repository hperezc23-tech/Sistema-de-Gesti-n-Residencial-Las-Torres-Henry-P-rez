using System;
using System.Collections.Generic;
using System.Text;

namespace SistemaResidencialLasTorres
{
    public class Residente
    {


        public string Nombres { get; set; }
        public string Apellidos { get; set; }
        public string CUI { get; set; }
        public string Telefono { get; set; }
        public string Celular { get; set; }
        public string Sexo { get; set; }
        public string TipoOcupacion { get; set; }

        public void MostrarDatos()
        {
            Console.WriteLine($"Nombre: {Nombres} {Apellidos}");
            Console.WriteLine($"CUI: {CUI}");
            Console.WriteLine($"Teléfono: {Telefono}");
            Console.WriteLine($"Celular: {Celular}");
            Console.WriteLine($"Sexo: {Sexo}");
            Console.WriteLine($"Tipo: {TipoOcupacion}");
        }
    }
}
