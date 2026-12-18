using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Control_de_Inventario
{
    public partial class frmInventario : Form

    {

        string codigo, producto;
        decimal costo;
        int existencia, minimo;
        bool registrado = false;



        public frmInventario()
        {
            InitializeComponent();
            rbtEntrada.Checked = true;
        }


        private bool Validar(Control c, bool ok, string msg)
        {
            epError.SetError(c, ok ? "" : msg);
            return ok;
        }

        private bool ValidarProducto()
        {
            bool v = true;

            v &= Validar(txtCodigo,
                txtCodigo.Text.Length == 3 && int.TryParse(txtCodigo.Text, out _)
                && !txtCodigo.Text.Contains("-") && !txtCodigo.Text.Contains("+"),
                "El código debe tener 3 dígitos");

            v &= Validar(txtProducto,
                txtProducto.Text.Trim() != "",
                "El producto no puede estar vacío");

            v &= Validar(txtCosto,
                decimal.TryParse(txtCosto.Text, out decimal c) && c > 0,
                "Debe ser un decimal mayor que 0");

            v &= Validar(txtExistencia,
                int.TryParse(txtExistencia.Text, out int e) && e >= 0,
                "Debe ser un entero de 0 en adelante");

            v &= Validar(txtMinimo,
                int.TryParse(txtMinimo.Text, out int m) && m > 0,
                "Debe ser un entero mayor que 0");

            return v;
        }

        private bool ValidarMovimiento()
        {
            bool ok = int.TryParse(txtMovimiento.Text, out int mov) && mov > 0;
            string msg = "Debe ser un entero mayor que 0";

            if (ok && rbtSalida.Checked && mov > existencia)
            {
                ok = false;
                msg = "La salida supera la existencia";
            }

            return Validar(txtMovimiento, ok, msg);
        }

        private void BloquearCampos(bool bloquear)
        {
            txtCodigo.ReadOnly = bloquear;
            txtProducto.ReadOnly = bloquear;
            txtCosto.ReadOnly = bloquear;
            txtExistencia.ReadOnly = bloquear;
            txtMinimo.ReadOnly = bloquear;
        }

        private void ActualizarResumen()
        {
            decimal valor = existencia * costo;
            lblResumen.Text = "Existencia actual: " + existencia +
                              "   Valor del inventario: RD$ " + valor.ToString("N2");
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (!ValidarProducto())
            {
                MessageBox.Show("Hay campos inválidos.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            codigo = txtCodigo.Text;
            producto = txtProducto.Text.Trim();
            costo = decimal.Parse(txtCosto.Text);
            existencia = int.Parse(txtExistencia.Text);
            minimo = int.Parse(txtMinimo.Text);
            registrado = true;

            ActualizarResumen();
            BloquearCampos(true);

            MessageBox.Show("Producto registrado.", "Información",
                MessageBoxButtons.OK, MessageBoxIcon.Information);



        }

        private void btnProducto_Click(object sender, EventArgs e)
        {
            txtCodigo.Clear();
            txtProducto.Clear();
            txtCosto.Clear();
            txtExistencia.Clear();
            txtMinimo.Clear();
            txtMovimiento.Clear();
            rbtEntrada.Checked = true;
            lblResumen.Text = "";
            epError.Clear();

            BloquearCampos(false);
            registrado = false;
            txtCodigo.Focus();
        }

        

        private void btnAplicar_Click(object sender, EventArgs e)
        {
            if (!registrado)
            {
                MessageBox.Show("Primero debe registrar un producto.", "Advertencia",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidarMovimiento())
            {
                MessageBox.Show("Hay campos inválidos.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int mov = int.Parse(txtMovimiento.Text);

            if (rbtEntrada.Checked)
                existencia += mov;
            else
                existencia -= mov;

            ActualizarResumen();
            txtMovimiento.Clear();

            MessageBox.Show("Movimiento aplicado.", "Información",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            if (existencia <= minimo)
            {
                MessageBox.Show("El producto " + producto + " está por reponer.",
                    "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        

        private void btnSalir_Click(object sender, EventArgs e)
        {
            DialogResult r = MessageBox.Show("¿Desea salir de la aplicación?", "Salir",
                 MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (r == DialogResult.Yes)
                Application.Exit();
        }
       
    }
}
