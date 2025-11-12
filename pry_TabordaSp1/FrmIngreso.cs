namespace pry_TabordaSp1
{
    public partial class FrmIngreso : Form
    {
        private Dictionary<string, (string Password, List<string> Modulo)> usuarios;

        public FrmIngreso()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            // con este codigo verifico que los campos no esten vacios
            if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
                string.IsNullOrWhiteSpace(txtContraseña.Text) ||
                lstModulo.SelectedItem == null)
            {
                MessageBox.Show("Por favor, complete todos los campos.", "Campos incompletos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                MessageBox.Show("¡Has ingresado al sistema correctamente!", "Ingreso exitoso", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            // limpio los campos 
            txtNombre.Text = "";
            txtContraseña.Text = "";
            lstModulo.Text = "";

            // y con este codigo vuelvo al inicio del formulario
            txtNombre.Focus();
        }
    }
}
