namespace pryBaldovinoAppRegistro
{
    public partial class frmAppRegistro : Form
    {
        public frmAppRegistro()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        DateTime vFecha;
        string vProducto;
        int vCantidad;
        int vPrecio;



        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            vFecha = dtpFecha.Value;
            vProducto = cboProducto.Text;
            vCantidad = Convert.ToInt32(numCantidad.Value);
            vPrecio = Convert.ToInt32(txtPrecio.Text);

            lblResultado.Text =
                vFecha.ToString() + " - "
                + vProducto.ToString() + " - Cantidad:"
                + vCantidad.ToString() + " - $"
                + vPrecio.ToString();

        }

        private void cboProducto_TextChanged(object sender, EventArgs e)
        {
            if (cboProducto.Text != "")
            {
                numCantidad.Enabled = true;
            }
        }

        private void txtPrecio_TextChanged(object sender, EventArgs e)
        {
            if (txtPrecio.Text != "")
            {
                btnRegistrar.Enabled = true;
            }
        }

        private void numCantidad_ValueChanged(object sender, EventArgs e)
        {
            if (numCantidad.Value > 0)
            {
                txtPrecio.Enabled = true;
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {

        }
    }
}
