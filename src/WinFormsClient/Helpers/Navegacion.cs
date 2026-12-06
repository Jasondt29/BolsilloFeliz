using WinFormsClient.Forms;

namespace WinFormsClient.Helpers
{
    public static class Navegacion
    {
        private static Func<Form>? siguienteFormulario;

        private static readonly Dictionary<string, Func<Form>>
            formularios = new()
        {
            { "btnInicio", () => new FrmInicio() },
            { "btnCuentas", () => new FrmCuentas() },
            { "btnTransacciones", () => new FrmTransacciones() },
            { "btnCategorias", () => new FrmCategorias() },
            { "btnPresupuestos", () => new FrmPresupuestos() },
            { "btnAhorros", () => new FrmAhorros() },
            { "btnEntidades", () => new FrmEntidades() }

            // Formularios pendientes de crear
            // { "btnTransferencias", () => new FrmTransferencias() },
            // { "btnDeudas", () => new FrmDeudas() },
            // { "btnPrestamos", () => new FrmPrestamos() }
        };

        public static void Configurar(Form formulario)
        {
            foreach (var elemento in formularios)
            {
                var controles = formulario.Controls.Find(
                    elemento.Key, true);

                if (controles.FirstOrDefault() is Button boton)
                {
                    boton.Click -= BotonNavegacion_Click;
                    boton.Click += BotonNavegacion_Click;
                }
            }

            var controlesCerrar = formulario.Controls.Find(
                "btnCerrarSesion", true);

            if (controlesCerrar.FirstOrDefault() is Button btnCerrar)
            {
                btnCerrar.Click -= BtnCerrarSesion_Click;
                btnCerrar.Click += BtnCerrarSesion_Click;
            }
        }

        public static void Iniciar(Form formularioInicial)
        {
            Form? formulario = formularioInicial;

            siguienteFormulario = null;

            try
            {
                while (formulario != null)
                {
                    if (!SesionUsuario.EstaAutenticado)
                    {
                        formulario.Dispose();
                        break;
                    }

                    siguienteFormulario = null;

                    using (formulario)
                    {
                        formulario.ShowDialog();
                    }

                    if (!SesionUsuario.EstaAutenticado)
                        break;

                    var crearFormulario = siguienteFormulario;

                    formulario = crearFormulario?.Invoke();
                }
            }
            finally
            {
                siguienteFormulario = null;
                SesionUsuario.CerrarSesion();
            }
        }

        private static void BotonNavegacion_Click(
            object? sender, EventArgs e)
        {
            if (sender is not Button boton)
                return;

            var origen = boton.FindForm();

            if (origen == null)
                return;

            if (!SesionUsuario.EstaAutenticado)
            {
                origen.Close();
                return;
            }

            if (!formularios.TryGetValue(
                boton.Name, out var crearFormulario))
                return;

            // Evitar abrir el mismo formulario
            string nombreFormulario =
                "Frm" + boton.Name.Substring(3);

            if (origen.GetType().Name == nombreFormulario)
                return;

            siguienteFormulario = crearFormulario;

            origen.Close();
        }

        private static void BtnCerrarSesion_Click(
            object? sender, EventArgs e)
        {
            var respuesta = MessageBox.Show(
                "¿Deseas cerrar sesión?",
                "Cerrar sesión",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);

            if (respuesta != DialogResult.Yes)
                return;

            siguienteFormulario = null;

            SesionUsuario.CerrarSesion();

            if (sender is Button boton)
            {
                boton.FindForm()?.Close();
            }
        }
    }
}