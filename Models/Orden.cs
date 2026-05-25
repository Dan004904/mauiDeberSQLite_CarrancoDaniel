using mauiDeberSQLite.Models;
using System;
using System.Collections.Generic;
using System.Text;


namespace mauiDeberSQLite
{
    public class Orden
    {
        public int Id { get; set; }
        public string Cliente { get; set; }
        public string Direccion { get; set; }
        public string Fecha { get; set; }

        public List<OrdenDetalle> Detalles { get; set; }
    }
}
