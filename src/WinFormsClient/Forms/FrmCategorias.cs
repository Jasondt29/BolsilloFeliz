using BolsilloFeliz.Application.DTOs;
using WinFormsClient.Helpers;
using WinFormsClient.Services;

namespace WinFormsClient.Forms
{
    public partial class FrmCategorias : Form
    {
        private const string RutaApi = "api/Categorias";

        private int idCategoriaEditando = 0;

        private bool procesando = false;

        public FrmCategorias()
        {
            InitializeComponent();

            ConfigurarControles();
            ConfigurarEventos();

            Navegacion.Configurar(this);
        }

        private void ConfigurarControles()
        {
            textNombre.MaxLength = 100;
            textDescripcion.MaxLength = 250;

            cmbTipo.DropDownStyle =
                ComboBoxStyle.DropDownList;

            cmbTipo.SelectedIndex = 0;

            // Configuración de la tabla
            dgvCategorias.AutoGenerateColumns = false;
            dgvCategorias.AllowUserToAddRows = false;
            dgvCategorias.AllowUserToDeleteRows = false;
            dgvCategorias.ReadOnly = true;
            dgvCategorias.MultiSelect = false;

            dgvCategorias.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            colEditar.Text = "Editar";
            colEditar.UseColumnTextForButtonValue = true;

            colEliminar.Text = "Eliminar";
            colEliminar.UseColumnTextForButtonValue = true;

            // Permitir cancelar la edición con Escape
            KeyPreview = true;
        }

        //private void ConfigurarEventos()
        //{
        //    btnAgregar.Click += btnAgregar_Click;

        //    btnCerrarSesion.Click += btnCerrarSesion_Click;

        //    dgvCategorias.CellContentClick +=
        //        dgvCategorias_CellContentClick;

        //    KeyDown += FrmCategorias_KeyDown;

        //    btnCuentas.Click += ModuloPendiente_Click;
        //    btnTransacciones.Click += btnTransacciones_Click;
        //    btnTransferencias.Click += ModuloPendiente_Click;
        //    btnAhorros.Click += ModuloPendiente_Click;
        //    btnEntidades.Click += btnEntidades_Click;
        //    btnPrestamos.Click += ModuloPendiente_Click;
        //    btnDeudas.Click += ModuloPendiente_Click;

        //    FormClosing += FrmCategorias_FormClosing;

        //}


        private void ConfigurarEventos()
        {
            btnAgregar.Click += btnAgregar_Click;

            dgvCategorias.CellContentClick +=
                dgvCategorias_CellContentClick;

            KeyDown += FrmCategorias_KeyDown;
        }

        // Cargar el formulario
        private async void FrmCategorias_Load(
            object sender, EventArgs e)
        {
            if (!SesionUsuario.EstaAutenticado)
            {
                MostrarAdvertencia(
                    "Debes iniciar sesión.");

                Close();
                return;
            }

            lblUsuario.Text =
                SesionUsuario.NombreCompleto;

            try
            {
                CambiarEstadoProcesando(true);

                await CargarCategoriasAsync();
            }
            catch (Exception ex)
            {
                ManejarError(ex);
            }
            finally
            {
                CambiarEstadoProcesando(false);
            }

            VerificarSesion();
        }

        // Consultar categorías desde la API
        private async Task CargarCategoriasAsync()
        {
            var categorias =
                await ApiClient.GetAsync<List<CategoriaDto>>(
                    RutaApi);

            dgvCategorias.Rows.Clear();

            foreach (var categoria in categorias)
            {
                int indice = dgvCategorias.Rows.Add();

                DataGridViewRow fila =
                    dgvCategorias.Rows[indice];

                fila.Cells[colNombre.Name].Value =
                    categoria.Nombre;

                fila.Cells[colDescripcion.Name].Value =
                    categoria.Descripcion ?? "";

                fila.Cells[colTipo.Name].Value =
                    categoria.Tipo ? "Ingreso" : "Gasto";

                // Guardar el objeto completo en la fila
                fila.Tag = categoria;
            }

            dgvCategorias.ClearSelection();
        }

        // Agregar o actualizar una categoría
        private async void btnAgregar_Click(
            object? sender, EventArgs e)
        {
            if (procesando)
                return;

            if (!ValidarCampos())
                return;

            var categoria = new CategoriaDto
            {
                IdCategoria = idCategoriaEditando,

                IdUsuario = SesionUsuario.IdUsuario,

                Nombre = textNombre.Text.Trim(),

                Tipo = cmbTipo.SelectedItem?
                    .ToString() == "Ingreso",

                Descripcion = string.IsNullOrWhiteSpace(
                    textDescripcion.Text)
                        ? null
                        : textDescripcion.Text.Trim()
            };

            bool editando = idCategoriaEditando != 0;

            try
            {
                CambiarEstadoProcesando(true);

                if (editando)
                {
                    // PUT: Actualizar categoría
                    await ApiClient.PutAsync(
                        $"{RutaApi}/{categoria.IdCategoria}",
                        categoria);
                }
                else
                {
                    // POST: Agregar categoría
                    await ApiClient.PostAsync(
                        RutaApi,
                        categoria);
                }

                LimpiarCampos();

                MostrarInformacion(
                    editando
                        ? "Categoría actualizada correctamente."
                        : "Categoría agregada correctamente.");

                await CargarCategoriasAsync();
            }
            catch (Exception ex)
            {
                ManejarError(ex);
            }
            finally
            {
                CambiarEstadoProcesando(false);
            }

            VerificarSesion();
        }

        // Detectar los botones de la tabla
        private async void dgvCategorias_CellContentClick(
            object? sender,
            DataGridViewCellEventArgs e)
        {
            if (procesando)
                return;

            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            DataGridViewRow fila =
                dgvCategorias.Rows[e.RowIndex];

            if (fila.Tag is not CategoriaDto categoria)
                return;

            string columna =
                dgvCategorias.Columns[e.ColumnIndex].Name;

            if (columna == colEditar.Name)
            {
                PrepararEdicion(categoria);
            }
            else if (columna == colEliminar.Name)
            {
                await EliminarCategoriaAsync(categoria);
            }
        }

        // Cargar los datos de la categoría para editarla
        private void PrepararEdicion(CategoriaDto categoria)
        {
            idCategoriaEditando =
                categoria.IdCategoria;

            textNombre.Text =
                categoria.Nombre;

            textDescripcion.Text =
                categoria.Descripcion ?? "";

            cmbTipo.SelectedItem =
                categoria.Tipo ? "Ingreso" : "Gasto";

            lblNuevaCategoria.Text =
                "Editar categoría";

            btnAgregar.Text =
                "Actualizar";

            textNombre.Focus();
            textNombre.SelectAll();
        }

        // Eliminar categoría mediante la API
        private async Task EliminarCategoriaAsync(
            CategoriaDto categoria)
        {
            DialogResult respuesta = MessageBox.Show(
                $"¿Deseas eliminar la categoría " +
                $"\"{categoria.Nombre}\"?",
                "Eliminar categoría",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);

            if (respuesta != DialogResult.Yes)
                return;

            try
            {
                CambiarEstadoProcesando(true);

                await ApiClient.DeleteAsync(
                    $"{RutaApi}/{categoria.IdCategoria}");

                if (idCategoriaEditando ==
                    categoria.IdCategoria)
                {
                    LimpiarCampos();
                }

                MostrarInformacion(
                    "Categoría eliminada correctamente.");

                await CargarCategoriasAsync();
            }
            catch (Exception ex)
            {
                ManejarError(ex);
            }
            finally
            {
                CambiarEstadoProcesando(false);
            }

            VerificarSesion();
        }

        // Validar los campos del formulario
        private bool ValidarCampos()
        {
            if (string.IsNullOrWhiteSpace(textNombre.Text))
            {
                MostrarAdvertencia(
                    "Debes ingresar el nombre de la categoría.");

                textNombre.Focus();
                return false;
            }

            if (cmbTipo.SelectedItem?.ToString()
                is not ("Ingreso" or "Gasto"))
            {
                MostrarAdvertencia(
                    "Debes seleccionar el tipo de categoría.");

                cmbTipo.Focus();
                return false;
            }

            return true;
        }

        // Limpiar campos y cancelar edición
        private void LimpiarCampos()
        {
            idCategoriaEditando = 0;

            textNombre.Clear();
            textDescripcion.Clear();

            cmbTipo.SelectedIndex = 0;

            lblNuevaCategoria.Text =
                "Nueva categoría";

            btnAgregar.Text =
                "Agregar";

            dgvCategorias.ClearSelection();
        }

        // Cancelar la edición presionando Escape
        private void FrmCategorias_KeyDown(
            object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape && !procesando)
            {
                LimpiarCampos();

                textNombre.Focus();

                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        // Habilitar o deshabilitar los controles
        private void CambiarEstadoProcesando(bool estado)
        {
            procesando = estado;

            btnAgregar.Enabled = !estado;
            btnCerrarSesion.Enabled = !estado;

            textNombre.Enabled = !estado;
            textDescripcion.Enabled = !estado;
            cmbTipo.Enabled = !estado;

            dgvCategorias.Enabled = !estado;
            pnlMenu.Enabled = !estado;

            UseWaitCursor = estado;

            if (estado)
            {
                btnAgregar.Text = "Procesando...";
            }
            else
            {
                btnAgregar.Text =
                    idCategoriaEditando == 0
                        ? "Agregar"
                        : "Actualizar";
            }
        }

        // Cerrar sesión
        private void btnCerrarSesion_Click(
            object? sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show(
                "¿Deseas cerrar sesión?",
                "Cerrar sesión",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);

            if (respuesta != DialogResult.Yes)
                return;

            SesionUsuario.CerrarSesion();

            Close();
        }

        // Verificar si el token sigue disponible
        private void VerificarSesion()
        {
            if (!SesionUsuario.EstaAutenticado)
            {
                Close();
            }
        }

        // Evitar cerrar el formulario durante una petición
        private void FrmCategorias_FormClosing(
            object? sender, FormClosingEventArgs e)
        {
            if (procesando &&
                e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
            }
        }

        // Mostrar errores
        private void ManejarError(Exception ex)
        {
            MessageBox.Show(
                ex.Message,
                "BolsilloFeliz",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }

        private void MostrarAdvertencia(string mensaje)
        {
            MessageBox.Show(
                mensaje,
                "BolsilloFeliz",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }

        private void MostrarInformacion(string mensaje)
        {
            MessageBox.Show(
                mensaje,
                "BolsilloFeliz",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        //// Módulos pendientes de implementar
        //private void ModuloPendiente_Click(
        //    object? sender, EventArgs e)
        //{
        //    if (sender is Button boton)
        //    {
        //        MostrarInformacion(
        //            $"El módulo {boton.Text.Trim()} " +
        //            "todavía no está disponible.");
        //    }
        //}

        //private void btnInicio_Click(
        //    object sender, EventArgs e)
        //{
        //    ModuloPendiente_Click(sender, e);
        //}

        //private void btnPresupuestos_Click(
        //    object sender, EventArgs e)
        //{
        //    ModuloPendiente_Click(sender, e);
        //}

        private void lblUsuario_Click(
            object sender, EventArgs e)
        {
            MostrarInformacion(
                $"Usuario: {SesionUsuario.NombreCompleto}\n" +
                $"Correo: {SesionUsuario.Email}");
        }

        private void pnlSuperior_Paint(
            object sender, PaintEventArgs e)
        {
        }

    //    private async void btnTransacciones_Click(
    //object? sender, EventArgs e)
    //    {
    //        if (procesando)
    //            return;

    //        Hide();

    //        try
    //        {
    //            using var frmTransacciones =
    //                new FrmTransacciones();

    //            frmTransacciones.ShowDialog();
    //        }
    //        finally
    //        {
    //            if (SesionUsuario.EstaAutenticado)
    //            {
    //                Show();
    //            }
    //            else
    //            {
    //                Close();
    //            }
    //        }

    //        if (!SesionUsuario.EstaAutenticado)
    //            return;

    //        try
    //        {
    //            CambiarEstadoProcesando(true);

    //            await CargarCategoriasAsync();
    //        }
    //        catch (Exception ex)
    //        {
    //            ManejarError(ex);
    //        }
    //        finally
    //        {
    //            CambiarEstadoProcesando(false);
    //        }

    //        VerificarSesion();
    //    }
    }
}