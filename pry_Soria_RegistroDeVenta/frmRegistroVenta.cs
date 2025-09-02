using System.Diagnostics;
using System.Diagnostics.Eventing.Reader;

namespace pry_Soria_RegistroDeVenta
{
    [DebuggerDisplay($"{{{nameof(GetDebuggerDisplay)}(),nq}}")]
    public partial class frmRegistroVenta : Form
    {
        public frmRegistroVenta()
        {
            InitializeComponent();
        }
        DateTime vFecha = DateTime.Now;
        string vProducto = "";
        int vCantidad = 0;
        int vPrecio = 0;

        private void cmbProducto_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbProducto.SelectedIndex != -1)
            {
                btnRegistrar.Enabled = true;
            }
            else
            {
                btnRegistrar.Enabled = false;
            }

;
        }

        private void nmcCantidad_KeyUp(object sender, KeyEventArgs e)
        {

        }

        private string GetDebuggerDisplay()
        {
            return ToString();
        }

        private void dtpFecha_ValueChanged(object sender, EventArgs e)
        {

        }

        private void cmbProducto_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            vFecha = dtpFecha.Value;
            vProducto = cmbProducto.Text;
            vCantidad = Convert.ToInt32(nmcCantidad.Value);
            vPrecio = Convert.ToInt32(txtPrecioUnitario.Text);

            lblResultado.Text = vFecha + " " + vProducto + " " + vCantidad + " " + vPrecio;

           
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            dtpFecha.Value = DateTime.Now;
            cmbProducto.SelectedIndex = -1;
            nmcCantidad.Value = 0;
            txtPrecioUnitario.Text = "";
            cmbProducto.Focus();

        }
    }
}


