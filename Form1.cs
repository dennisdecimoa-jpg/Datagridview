namespace Datagridview
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dgvproductos.Columns.Add("codigo", "Código");

            dgvproductos.Columns.Add("producto", "Producto");

            dgvproductos.Columns.Add("precio", "Precio");

            dgvproductos.Columns.Add("cantidad", "Cantidad");

            dgvproductos.Columns.Add("total", "Total");
        }

        private void btnagregar_Click(object sender, EventArgs e)
        {
            if (txtcodigo.Text == "" || txtproducto.Text == "" || txtprecio.Text == "" || txtcantidad.Text == "")
            {
                MessageBox.Show("No se permiten campos vacios");
                return;
            }

            double precio = double.Parse(txtprecio.Text);
            int cantidad = int.Parse(txtcantidad.Text);
            double total = precio * cantidad;

            dgvproductos.Rows.Add(txtcodigo.Text, txtproducto.Text
                , precio, cantidad, total);
        }

        private void btnlimpiar_Click(object sender, EventArgs e)
        {
            txtcantidad.Clear();
            txtprecio.Clear();
            txtcodigo.Clear();
            txtproducto.Clear();
        }

        private void btneliminar_Click(object sender, EventArgs e)
        {
            if (dgvproductos.SelectedRows.Count > 0)
            {
                dgvproductos.Rows.RemoveAt(dgvproductos.SelectedRows[0].Index);
            }
            else
            {
                MessageBox.Show("Seleccione una fila");
            }
        }

        private void btsalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
