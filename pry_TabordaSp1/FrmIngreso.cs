namespace pry_TabordaSp1
{
    public partial class FrmRegistro : Form
    {
        public FrmRegistro()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            string usuarioValido = "admin";
            string contraseñaValida = "1234";

            // Comparar con lo ingresado
            if (txtNombre.Text == usuarioValido && txtContraseña.Text == contraseñaValida)
            {
                MessageBox.Show("Ingreso correcto. Bienvenido!", "Acceso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Usuario o contraseña incorrectos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            // Limpiar los campos
            txtNombre.Clear();
            txtContraseña.Clear();
            txtNombre.Focus();
        }
    }
}

        
    

