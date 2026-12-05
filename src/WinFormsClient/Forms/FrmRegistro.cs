//using WinFormsClient.Helpers;

//namespace WinFormsClient.Forms
//{
//    public partial class FrmRegistro : Form
//    {
//        public FrmRegistro()
//        {
//            InitializeComponent();

//            Estilos.Redondear(pnlRegistro, 10);
//            Estilos.Redondear(btnRegistrarse, 5);

//            Estilos.Redondear(pnlNombres, 4);
//            Estilos.Redondear(pnlApellidos, 4);
//            Estilos.Redondear(pnlCorreo, 4);
//            Estilos.Redondear(pnlContrasena, 4);
//        }

//        private void picMostrar_Click(object sender, EventArgs e)
//        {
//            txtContrasena.UseSystemPasswordChar =
//                !txtContrasena.UseSystemPasswordChar;

//            picMostrar.Image = txtContrasena.UseSystemPasswordChar
//                ? Properties.Resources.Mostrar
//                : Properties.Resources.Ocultar;
//        }

//        private void lnkIniciarSesion_LinkClicked(
//            object sender,
//            LinkLabelLinkClickedEventArgs e)
//        {
//            Close();
//        }

//        private void btnRegistrarse_Click(
//            object sender,
//            EventArgs e)
//        {
//            if (string.IsNullOrWhiteSpace(txtNombres.Text))
//            {
//                MostrarAdvertencia("Debes ingresar tus nombres.");
//                txtNombres.Focus();
//                return;
//            }

//            if (string.IsNullOrWhiteSpace(txtApellidos.Text))
//            {
//                MostrarAdvertencia("Debes ingresar tus apellidos.");
//                txtApellidos.Focus();
//                return;
//            }

//            if (string.IsNullOrWhiteSpace(txtCorreo.Text))
//            {
//                MostrarAdvertencia(
//                    "Debes ingresar tu correo electrónico.");

//                txtCorreo.Focus();
//                return;
//            }

//            if (string.IsNullOrWhiteSpace(txtContrasena.Text))
//            {
//                MostrarAdvertencia(
//                    "Debes ingresar una contraseña.");

//                txtContrasena.Focus();
//                return;
//            }

//            // Aquí se implementará el registro
//            // mediante la API de BolsilloFeliz.
//        }

//        private void MostrarAdvertencia(string mensaje)
//        {
//            MessageBox.Show(
//                mensaje,
//                "BolsilloFeliz",
//                MessageBoxButtons.OK,
//                MessageBoxIcon.Warning);
//        }
//    }
//}


using System.Net.Mail;
using BolsilloFeliz.Application.DTOs;
using WinFormsClient.Helpers;
using WinFormsClient.Services;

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

            txtNombres.MaxLength = 100;
            txtApellidos.MaxLength = 100;
            txtCorreo.MaxLength = 254;
            txtContrasena.MaxLength = 100;

            txtContrasena.UseSystemPasswordChar = true;

            AcceptButton = btnRegistrarse;
        }

        private async void btnRegistrarse_Click(
            object sender, EventArgs e)
        {
            if (!ValidarCampos())
                return;

            var usuario = new UsuarioDto
            {
                Nombres = txtNombres.Text.Trim(),
                Apellidos = txtApellidos.Text.Trim(),
                Email = txtCorreo.Text.Trim().ToLowerInvariant(),
                Password = txtContrasena.Text,
                Estado = true
            };

            try
            {
                btnRegistrarse.Enabled = false;
                btnRegistrarse.Text = "Registrando...";
                lnkIniciarSesion.Enabled = false;
                UseWaitCursor = true;

                await ApiClient.PostAsync(
                    "api/Usuarios",
                    usuario,
                    requiereToken: false);

                MessageBox.Show(
                    "Usuario registrado correctamente. " +
                    "Ya puedes iniciar sesión.",
                    "BolsilloFeliz",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LimpiarCampos();

                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Error de registro",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                btnRegistrarse.Enabled = true;
                btnRegistrarse.Text = "Registrarse";
                lnkIniciarSesion.Enabled = true;
                UseWaitCursor = false;
            }
        }

        private bool ValidarCampos()
        {
            if (string.IsNullOrWhiteSpace(txtNombres.Text))
            {
                MostrarAdvertencia(
                    "Debes ingresar tus nombres.");

                txtNombres.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtApellidos.Text))
            {
                MostrarAdvertencia(
                    "Debes ingresar tus apellidos.");

                txtApellidos.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtCorreo.Text))
            {
                MostrarAdvertencia(
                    "Debes ingresar tu correo electrónico.");

                txtCorreo.Focus();
                return false;
            }

            if (!CorreoValido(txtCorreo.Text.Trim()))
            {
                MostrarAdvertencia(
                    "Debes ingresar un correo electrónico válido.");

                txtCorreo.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtContrasena.Text))
            {
                MostrarAdvertencia(
                    "Debes ingresar una contraseña.");

                txtContrasena.Focus();
                return false;
            }

            if (txtContrasena.Text.Length < 8)
            {
                MostrarAdvertencia(
                    "La contraseña debe tener al menos 8 caracteres.");

                txtContrasena.Focus();
                return false;
            }

            return true;
        }

        private bool CorreoValido(string correo)
        {
            return MailAddress.TryCreate(
                correo, out var direccion)
                && direccion.Address.Equals(
                    correo,
                    StringComparison.OrdinalIgnoreCase);
        }

        private void LimpiarCampos()
        {
            txtNombres.Clear();
            txtApellidos.Clear();
            txtCorreo.Clear();
            txtContrasena.Clear();
        }

        private void picMostrar_Click(
            object sender, EventArgs e)
        {
            txtContrasena.UseSystemPasswordChar =
                !txtContrasena.UseSystemPasswordChar;

            picMostrar.Image =
                txtContrasena.UseSystemPasswordChar
                    ? Properties.Resources.Mostrar
                    : Properties.Resources.Ocultar;
        }

        private void lnkIniciarSesion_LinkClicked(
            object sender,
            LinkLabelLinkClickedEventArgs e)
        {
            Close();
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
