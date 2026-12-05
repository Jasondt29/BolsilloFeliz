using BolsilloFeliz.Application.DTOs;
using WinFormsClient.DTOs;
using WinFormsClient.Helpers;
using WinFormsClient.Services;

namespace WinFormsClient.Forms
{
    public partial class FrmLogin : Form
    {
        public FrmLogin()
        {
            InitializeComponent();

            Estilos.Redondear(pnlLogin, 10);
            Estilos.Redondear(btnIniciarSesion, 5);
            Estilos.Redondear(pnlCorreo, 4);
            Estilos.Redondear(pnlContrasena, 4);

            txtContrasena.UseSystemPasswordChar = true;

            btnIniciarSesion.Click += btnIniciarSesion_Click;
            lnkRegistro.LinkClicked += lnkRegistro_LinkClicked;

            AcceptButton = btnIniciarSesion;
        }

        //private async void btnIniciarSesion_Click(
        //    object? sender, EventArgs e)
        //{
        //    if (string.IsNullOrWhiteSpace(txtCorreo.Text))
        //    {
        //        MostrarAdvertencia(
        //            "Debes ingresar tu correo electrónico.");

        //        txtCorreo.Focus();
        //        return;
        //    }

        //    if (string.IsNullOrWhiteSpace(txtContrasena.Text))
        //    {
        //        MostrarAdvertencia(
        //            "Debes ingresar tu contraseña.");

        //        txtContrasena.Focus();
        //        return;
        //    }

        //    var datos = new LoginDto
        //    {
        //        Email = txtCorreo.Text.Trim(),
        //        Password = txtContrasena.Text
        //    };

        //    try
        //    {
        //        btnIniciarSesion.Enabled = false;
        //        btnIniciarSesion.Text = "Iniciando sesión...";
        //        lnkRegistro.Enabled = false;
        //        UseWaitCursor = true;

        //        var respuesta =
        //            await ApiClient.PostAsync<LoginRespuestaDto>(
        //                "api/Usuarios/login",
        //                datos,
        //                requiereToken: false);

        //        SesionUsuario.IniciarSesion(respuesta);

        //        txtContrasena.Clear();

        //        UseWaitCursor = false;

        //        Hide();

        //        try
        //        {
        //            using var frmCategorias = new FrmCategorias();

        //            frmCategorias.ShowDialog();
        //        }
        //        finally
        //        {
        //            SesionUsuario.CerrarSesion();
        //            Show();
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show(
        //            ex.Message,
        //            "Error al iniciar sesión",
        //            MessageBoxButtons.OK,
        //            MessageBoxIcon.Error);
        //    }
        //    finally
        //    {
        //        btnIniciarSesion.Enabled = true;
        //        btnIniciarSesion.Text = "Iniciar sesión";
        //        lnkRegistro.Enabled = true;
        //        UseWaitCursor = false;
        //    }
        //}

        private async void btnIniciarSesion_Click(
    object? sender, EventArgs e)
        {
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
                    "Debes ingresar tu contraseña.");

                txtContrasena.Focus();
                return;
            }

            var datos = new LoginDto
            {
                Email = txtCorreo.Text.Trim(),
                Password = txtContrasena.Text
            };

            try
            {
                btnIniciarSesion.Enabled = false;
                btnIniciarSesion.Text = "Iniciando sesión...";
                lnkRegistro.Enabled = false;
                UseWaitCursor = true;

                var respuesta =
                    await ApiClient.PostAsync<LoginRespuestaDto>(
                        "api/Usuarios/login",
                        datos,
                        requiereToken: false);

                SesionUsuario.IniciarSesion(respuesta);

                txtContrasena.Clear();

                UseWaitCursor = false;

                Hide();

                // Iniciar la navegación centralizada
                Navegacion.Iniciar(new FrmCategorias());
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Error al iniciar sesión",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                SesionUsuario.CerrarSesion();

                Show();

                btnIniciarSesion.Enabled = true;
                btnIniciarSesion.Text = "Iniciar sesión";
                lnkRegistro.Enabled = true;
                UseWaitCursor = false;
            }
        }

        private void lnkRegistro_LinkClicked(
            object? sender,
            LinkLabelLinkClickedEventArgs e)
        {
            Hide();

            try
            {
                using var frmRegistro = new FrmRegistro();

                frmRegistro.ShowDialog();
            }
            finally
            {
                Show();
            }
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

        private void lblCorreo_Click(
            object sender, EventArgs e)
        {
            txtCorreo.Focus();
        }

        private void pnlContrasena_Paint(
            object sender, PaintEventArgs e)
        {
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