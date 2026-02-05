using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace T_Atiendo.Objects
{
    public class CardProduct
    {

        public int Id { get; set; }
        public string Title { get; set; }
        public string Precio { get; set; }
        public string ImagePath { get; set; }


        public CardProduct() {
            Id = -1;
            Title = string.Empty;
            ImagePath = string.Empty;
            Precio = string.Empty;
        }

        public CardProduct(int id, string title,string imagePath, string precio)
        {
            Id = id;
            Title = title;
            ImagePath = imagePath;
            Precio = precio;
        }

    }
}
