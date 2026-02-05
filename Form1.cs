using Newtonsoft.Json;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using T_Atiendo.Objects;


namespace T_Atiendo
{
    public partial class Form1 : Form
    {
        private List<CardProduct> card_Products = new List<CardProduct>();
        private Productos[] productos;

        public Form1()
        {
            InitializeComponent();
            GetProductos();
        }

        [DllImport("user32.DLL", EntryPoint = "ReleaseCapture")]
        private extern static void ReleaseCapture();

        [DllImport("user32.DLL", EntryPoint = "SendMessage")]
        private extern static void SendMesagge(System.IntPtr hWnd, int wMsg, int wParam, int lParam);

        private void panel_Top_MouseDown(object sender, MouseEventArgs e)
        {
            ReleaseCapture();
            SendMesagge(this.Handle, 0x112, 0xf012, 0);
        }

        private void agBtn_cerrar_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void agBtn_minimizar_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Normal;
            agBtn_minimizar.Visible = false;
            agBtn_maximizar.Visible = true;
        }

        private void agBtn_restaurar_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void agBtn_maximizar_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            agBtn_maximizar.Visible = false;
            agBtn_minimizar.Visible = true;
        }

        private void agbtn_frutas_Click(object sender, EventArgs e)
        {
            clearValuesProduct();
            String[] frutas = { "Manzana Roja", "Platano", "Jitomate Rojo", "Uva Roja", "Mango Manila", "Aguacate" };
            String[] Verduras = { "Acelga", "Espinaca", "Lechuga Romana", "Berro", "Verdolaga", "Acelga roja" };
            CardProduct[] cardsProducts = new CardProduct[frutas.Length];
            int secuencia = 100;
            int idx = 0;
            foreach (string ftr in frutas)
            {

                var guid = Guid.NewGuid();
                var justNumbers = new String(guid.ToString().Where(Char.IsDigit).ToArray());
                var seed = int.Parse(justNumbers.Substring(0, 4));
                var random = new Random(seed);
                var value = random.Next(15, 30);

                CardProduct cardProduct = new CardProduct();
                cardProduct.Precio = value.ToString();
                cardProduct.Title = ftr;
                secuencia += secuencia + 10;
                cardProduct.Id = secuencia;
                cardProduct.ImagePath = "D:\\Trabajo\\Huerto23\\TATiendoGUI\\imgs\\tomate.jpg";

                cardsProducts[idx] = cardProduct;
                idx++;
            }

            foreach (CardProduct cardProduc in cardsProducts)
            {
                Panel panel = createCardProductos(cardProduc);
                this.panelDinamicPrincipal.Controls.Add(panel);
            }
        }


        public Panel createCardProductos(CardProduct cardProduc) 
        {
            Panel panel;

            panel = new Panel();
            panel.BackColor = Color.White;
            panel.BorderStyle = BorderStyle.FixedSingle;
            panel.Name = String.Format("PnlProducto{0}", cardProduc.Id);
            panel.Size = new Size(200, 200);
            panel.Margin = new Padding(10);
            panel.Tag = cardProduc.Id;

            //Create picture box
            PictureBox picbox;
            picbox = new PictureBox();
            picbox.Name = String.Format("PbProductoImg{0}", cardProduc.Id);
            picbox.Image = Image.FromFile(cardProduc.ImagePath);
            picbox.Location = new Point(5, 7);
            picbox.Size = new Size(180, 110);
            picbox.SizeMode = PictureBoxSizeMode.Zoom;
            picbox.Tag = cardProduc.Id;

            panel.Controls.Add(picbox);

            //Create title label

            Label labelTitle;
            labelTitle = new Label();
            labelTitle.AutoSize = true;
            labelTitle.Font = new Font("Arial", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelTitle.Location = new Point(5, 130);
            labelTitle.Name = String.Format("LblProductoTitle{0}", cardProduc.Id);
            labelTitle.Size = new Size(151, 24);
            labelTitle.Text = cardProduc.Title;
            labelTitle.Tag = cardProduc.Id;

            panel.Controls.Add(labelTitle);


            Label labelPrecio;
            labelPrecio = new Label();
            labelPrecio.AutoSize = true;
            labelPrecio.Font = new Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelPrecio.ForeColor = Color.Green;
            labelPrecio.Location = new Point(5, 170);
            labelPrecio.Name = String.Format("LblProductoPrecio{0}", cardProduc.Id);
            labelPrecio.Size = new Size(93, 19);
            labelPrecio.Text = String.Format("$ {0} / kg", cardProduc.Precio);
            labelPrecio.Tag = cardProduc.Id;

            panel.Controls.Add(labelPrecio);

            panel.DoubleClick += new EventHandler(SeleccionaPanelProducto_DoubleClick);
            foreach (Control c in panel.Controls)
            {
                c.DoubleClick += new EventHandler(SeleccionaPanelProducto_DoubleClick);
            }

            card_Products.Add(cardProduc);

            return panel;
        }

        private void SeleccionaPanelProducto_DoubleClick(object sender, EventArgs e)
        {
            Control control;
            int id;
            int index;
            CardProduct cardProduct;
            control = (Control)sender;
            id = (int)control.Tag;
            cardProduct = card_Products.Find(x => x.Id == id);
            this.agTb_Precio_Product.Texts = String.Format("$  {0}  kg", cardProduct.Precio);
            MessageBox.Show(String.Format("Seleccionaste {0} y tiene un precios de $ {1}", cardProduct.Title, cardProduct.Precio));
        }

        private void clearValuesProduct()
        {
            this.panelDinamicPrincipal.Controls.Clear();
            this.card_Products.Clear();
        }

        private void agbtn_verduras_Click(object sender, EventArgs e)
        {
            clearValuesProduct();
            String[] verduras = { "Acelga", "Espinaca", "Lechuga Romana", "Berro", "Verdolaga", "Acelga roja" };
            CardProduct[] cardsProducts = new CardProduct[verduras.Length];
            int idx = 0;
            foreach (Productos prd in productos)
            {

                CardProduct cardProduct = new CardProduct();
                cardProduct.Precio = prd.precio_producto;
                cardProduct.Title = prd.nombre_producto;
                cardProduct.Id = int.Parse(prd.ID);
                cardProduct.ImagePath = "D:\\Trabajo\\Huerto23\\TATiendoGUI\\imgs\\tomate.jpg";
                //cardProduct.ImagePath = String.Format("D:\\Trabajo\\Huerto23\\TATiendoGUI\\imgs\\{0}.jpg", prd.nombre_imagen_producto);
                cardsProducts[idx] = cardProduct;
                idx++;
            }

            foreach (CardProduct cardProduc in cardsProducts)
            {
                Panel panel = createCardProductos(cardProduc);
                this.panelDinamicPrincipal.Controls.Add(panel);
            }
        }

        private async Task GetProductos() 
        {
            HttpClient client = new HttpClient();
            HttpResponseMessage resp = await client.GetAsync("http://localhost:3000/productos");
            if (resp.IsSuccessStatusCode == true)
            {
                string respuestaJson = await resp.Content.ReadAsStringAsync();
                productos = JsonConvert.DeserializeObject<Productos[]>(respuestaJson);
            }
            else {
                MessageBox.Show("No exito ...");
            }
        }

    }
}
