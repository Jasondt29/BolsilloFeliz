using WinFormsClient.Helpers;

namespace WinFormsClient.Forms
{
    public partial class FrmRegistro : Form
    {
        public FrmRegistro()
        {
            InitializeComponent();

            Estilos.Redondear(pnlRegistro, 10);
            Estilos.Redondear(btnRegistrarse, 5);

            Estilos.Redondear(pnlNombres, 4);
            Estilos.Redondear(pnlApellidos, 4);
            Estilos.Redondear(pnlCorreo, 4);
            Estilos.Redondear(pnlContrasena, 4);
        }

        private void picMostrar_Click(object sender, EventArgs e)
        {
            txtContrasena.UseSystemPasswordChar =
                !txtContrasena.UseSystemPasswordChar;

            picMostrar.Image = txtContrasena.UseSystemPasswordChar
                ? Properties.Resources.Mostrar
                : Properties.Resources.Ocultar;
        }

        private void lnkIniciarSesion_LinkClicked(
            object sender,
            LinkLabelLinkClickedEventArgs e)
        {
            Close();
        }

        private void btnRegistrarse_Click(
            object sender,
            EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombres.Text))
            {
                MostrarAdvertencia("Debes ingresar tus nombres.");
                txtNombres.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtApellidos.Text))
            {
                MostrarAdvertencia("Debes ingresar tus apellidos.");
                txtApellidos.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtCorreo.Text))
            {
                MostrarAdvertencia(
                    "Debes ingresar tu correo electrónico.");

                txtCorreo.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtContrasena.Text))
            {
                MostrarAdvertencia(
                    "Debes ingresar una contraseña.");

                txtContrasena.Focus();
                return;
            }

            // Aquí se implementará el registro
            // mediante la API de BolsilloFeliz.
        }

        private void MostrarAdvertencia(string mensaje)
        {
            MessageBox.Show(
                mensaje,
                "BolsilloFeliz",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
    }
}



