using System;
using System.Collections.Generic;
using System.Text;

namespace mauiDeberSQLite.Models
{
    public class OrdenDetalle
    {
        public int Id { get; set; }
        public int OrdenId { get; set; }
        public int PizzaId { get; set; }
        public int Cantidad { get; set; }
        public string NombrePizza { get; set; }
    }
}
