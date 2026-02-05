using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace T_Atiendo.Objects
{
    class Productos
    {
        public string ID { get; set; }
        public string CreatedAt { get; set; }
        public string UpdatedAt { get; set; }
        public string DeletedAt { get; set; }
        public string nombre_producto { get; set; }
        public string descripcion_producto { get; set; }
        public string tipo_producto { get; set; }
        public string precio_producto { get; set; }
        public string unidad_producto { get; set; }
        public string nombre_imagen_producto { get; set; }
        public bool status_producto { get; set; }

    }
}
