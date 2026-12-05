using BolsilloFeliz.Application.DTOs;
using WinFormsClient.Helpers;
using WinFormsClient.Services;

namespace WinFormsClient.Forms
{
    public partial class FrmTransacciones : Form
    {
        private const string RutaApi = "api/Transacciones";

        private List<CuentaDto> cuentas = new();
        private List<CategoriaDto> categorias = new();

        private int idTransaccionEditando = 0;

        private bool procesando = false;

        private TransaccionDto? transaccionEditando;

        public FrmTransacciones()
        {
            InitializeComponent();

            ConfigurarControles();
            ConfigurarEventos();

            Navegacion.Configurar(this);
        }

        private void ConfigurarControles()
        {
            textNombre.MaxLength = 120;
            textDescripcion.MaxLength = 250;

            // Configurar monto
            nudMonto.DecimalPlaces = 2;
            nudMonto.Minimum = 0;
            nudMonto.Maximum = 922337203685477m;
            nudMonto.Increment = 0.01m;
            nudMonto.ThousandsSeparator = true;

            // Tipos de transacciones
            cmbTipo.Items.Clear();
            cmbTipo.Items.AddRange(new object[]
            {
                "Gasto",
                "Ingreso"
            });

            cmbTipo.SelectedIndex = 0;

            // Estados permitidos por la API
            cmbEstado.Items.Clear();
            cmbEstado.Items.AddRange(new object[]
            {
                "Completada",
                "Pendiente",
                "Anulada"
            });

            cmbEstado.SelectedIndex = 0;

            // Eliminar los elementos del diseñador
            cmbCatrgoria.Items.Clear();
            cmbCuenta.Items.Clear();

            // Configurar fecha
            dtpFecha.Format = DateTimePickerFormat.Custom;
            dtpFecha.CustomFormat = "dd-MM-yyyy";
            dtpFecha.Value = DateTime.Today;

            // Configurar tabla
            dgvTransacciones.AutoGenerateColumns = false;
            dgvTransacciones.AllowUserToAddRows = false;
            dgvTransacciones.AllowUserToDeleteRows = false;
            dgvTransacciones.ReadOnly = true;
            dgvTransacciones.MultiSelect = false;

            dgvTransacciones.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            colEditar.Text = "Editar";
            colEditar.UseColumnTextForButtonValue = true;

            colEliminar.Text = "Eliminar";
            colEliminar.UseColumnTextForButtonValue = true;

            colMonto.DefaultCellStyle.Format = "N2";

            colMonto.DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;

            // Cancelar edición con Escape
            KeyPreview = true;
        }

        //private void ConfigurarEventos()
        //{
        //    Load += FrmTransacciones_Load;

        //    btnAgregar.Click += btnAgregar_Click;

        //    cmbTipo.SelectedIndexChanged +=
        //        cmbTipo_SelectedIndexChanged;

        //    dgvTransacciones.CellContentClick +=
        //        dgvTransacciones_CellContentClick;

        //    btnCerrarSesion.Click += btnCerrarSesion_Click;

        //    btnCategorias.Click += btnCategorias_Click;

        //    KeyDown += FrmTransacciones_KeyDown;

        //    FormClosing += FrmTransacciones_FormClosing;

        //    // Formularios pendientes
        //    btnInicio.Click += ModuloPendiente_Click;
        //    btnCuentas.Click += ModuloPendiente_Click;
        //    btnTransferencias.Click += ModuloPendiente_Click;
        //    btnPresupuestos.Click += ModuloPendiente_Click;
        //    btnAhorros.Click += ModuloPendiente_Click;
        //    btnDeudas.Click += ModuloPendiente_Click;
        //    btnPrestamos.Click += ModuloPendiente_Click;
        //    btnEntidades.Click += ModuloPendiente_Click;
        //}

        private void ConfigurarEventos()
        {
            Load += FrmTransacciones_Load;

            btnAgregar.Click += btnAgregar_Click;

            cmbTipo.SelectedIndexChanged +=
                cmbTipo_SelectedIndexChanged;

            dgvTransacciones.CellContentClick +=
                dgvTransacciones_CellContentClick;

            KeyDown += FrmTransacciones_KeyDown;

            FormClosing += FrmTransacciones_FormClosing;
        }

        // Cargar formulario
        private async void FrmTransacciones_Load(
            object? sender, EventArgs e)
        {
            if (!SesionUsuario.EstaAutenticado)
            {
                MostrarAdvertencia(
                    "Debes iniciar sesión.");

                Close();
                return;
            }

            lblUsuario.Text =
                $"Hola, {SesionUsuario.NombreCompleto}";

            await EjecutarOperacionAsync(async () =>
            {
                await CargarCuentasAsync();
                await CargarCategoriasAsync();
                await CargarTransaccionesAsync();
            });
        }

        // Obtener las cuentas del usuario
        private async Task CargarCuentasAsync()
        {
            cuentas =
                await ApiClient.GetAsync<List<CuentaDto>>(
                    "api/Cuentas");

            cmbCuenta.DataSource = null;

            cmbCuenta.DisplayMember =
                nameof(CuentaDto.Nombre);

            cmbCuenta.ValueMember =
                nameof(CuentaDto.IdCuenta);

            cmbCuenta.DataSource = cuentas
                .OrderBy(c => c.Nombre)
                .ToList();

            cmbCuenta.SelectedIndex = -1;
        }

        // Obtener las categorías del usuario
        private async Task CargarCategoriasAsync()
        {
            categorias =
                await ApiClient.GetAsync<List<CategoriaDto>>(
                    "api/Categorias");

            FiltrarCategorias();
        }

        // Filtrar categorías por tipo
        private void FiltrarCategorias()
        {
            bool esIngreso =
                cmbTipo.SelectedItem?.ToString() == "Ingreso";

            var categoriasFiltradas = categorias
                .Where(c => c.Tipo == esIngreso)
                .OrderBy(c => c.Nombre)
                .ToList();

            cmbCatrgoria.DataSource = null;

            cmbCatrgoria.DisplayMember =
                nameof(CategoriaDto.Nombre);

            cmbCatrgoria.ValueMember =
                nameof(CategoriaDto.IdCategoria);

            cmbCatrgoria.DataSource =
                categoriasFiltradas;

            cmbCatrgoria.SelectedIndex = -1;
        }

        // Cambiar categorías al cambiar el tipo
        private void cmbTipo_SelectedIndexChanged(
            object? sender, EventArgs e)
        {
            FiltrarCategorias();
        }

        // Obtener las transacciones del usuario
        private async Task CargarTransaccionesAsync()
        {
            var transacciones =
                await ApiClient.GetAsync<List<TransaccionDto>>(
                    RutaApi);

            dgvTransacciones.Rows.Clear();

            foreach (var transaccion in transacciones
                .OrderByDescending(t => t.Fecha)
                .ThenByDescending(t => t.IdTransaccion))
            {
                string nombreCuenta = cuentas
                    .FirstOrDefault(c =>
                        c.IdCuenta == transaccion.IdCuenta)
                    ?.Nombre ?? "Sin cuenta";

                int indice = dgvTransacciones.Rows.Add();

                DataGridViewRow fila =
                    dgvTransacciones.Rows[indice];

                fila.Cells[colFecha.Name].Value =
                    transaccion.Fecha.ToString("dd-MM-yyyy");

                fila.Cells[colNombre.Name].Value =
                    transaccion.Nombre;

                fila.Cells[colTipo.Name].Value =
                    transaccion.Tipo;

                fila.Cells[colMonto.Name].Value =
                    transaccion.Monto;

                fila.Cells[colCuenta.Name].Value =
                    nombreCuenta;

                fila.Cells[colEstado.Name].Value =
                    transaccion.Estado;

                // Guardar la transacción completa
                fila.Tag = transaccion;

                // Colores según el tipo
                if (transaccion.Tipo == "Ingreso")
                {
                    fila.Cells[colMonto.Name]
                        .Style.ForeColor = Color.FromArgb(
                            0, 136, 63);
                }
                else if (transaccion.Tipo == "Gasto")
                {
                    fila.Cells[colMonto.Name]
                        .Style.ForeColor = Color.FromArgb(
                            199, 37, 53);
                }

                // Colores según el estado
                switch (transaccion.Estado)
                {
                    case "Completada":

                        fila.Cells[colEstado.Name]
                            .Style.ForeColor = Color.FromArgb(
                                0, 136, 63);

                        break;

                    case "Pendiente":

                        fila.Cells[colEstado.Name]
                            .Style.ForeColor = Color.DarkOrange;

                        break;

                    case "Anulada":

                        fila.Cells[colEstado.Name]
                            .Style.ForeColor = Color.FromArgb(
                                199, 37, 53);

                        break;
                }
            }

            dgvTransacciones.ClearSelection();
        }

        // Agregar o actualizar una transacción
        private async void btnAgregar_Click(
            object? sender, EventArgs e)
        {
            if (procesando || !ValidarCampos())
                return;

            var cuenta =
                (CuentaDto)cmbCuenta.SelectedItem!;

            var categoria =
                (CategoriaDto)cmbCatrgoria.SelectedItem!;

            var transaccion = new TransaccionDto
            {
                IdTransaccion = idTransaccionEditando,

                IdUsuario = SesionUsuario.IdUsuario,

                IdCuenta = cuenta.IdCuenta,

                IdCategoria = categoria.IdCategoria,

                Nombre = textNombre.Text.Trim(),

                Tipo = cmbTipo.SelectedItem!.ToString()!,

                Monto = nudMonto.Value,

                Fecha = dtpFecha.Value.Date,

                Estado = cmbEstado.SelectedItem!.ToString()!,

                Descripcion = string.IsNullOrWhiteSpace(
                    textDescripcion.Text)
                        ? null
                        : textDescripcion.Text.Trim()
            };

            bool editando = idTransaccionEditando != 0;

            await EjecutarOperacionAsync(async () =>
            {
                if (editando)
                {
                    await ApiClient.PutAsync(
                        $"{RutaApi}/{transaccion.IdTransaccion}",
                        transaccion);
                }
                else
                {
                    await ApiClient.PostAsync(
                        RutaApi,
                        transaccion);
                }

                LimpiarCampos();

                MostrarInformacion(
                    editando
                        ? "Transacción actualizada correctamente."
                        : "Transacción agregada correctamente.");

                await CargarTransaccionesAsync();
            });
        }

        // Detectar los botones Editar y Eliminar
        private async void dgvTransacciones_CellContentClick(
            object? sender,
            DataGridViewCellEventArgs e)
        {
            if (procesando)
                return;

            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            var fila = dgvTransacciones.Rows[e.RowIndex];

            if (fila.Tag is not TransaccionDto transaccion)
                return;

            string columna =
                dgvTransacciones.Columns[e.ColumnIndex].Name;

            // Evitar modificar movimientos de otros módulos
            if (transaccion.Tipo is not ("Gasto" or "Ingreso"))
            {
                if (columna == colEditar.Name ||
                    columna == colEliminar.Name)
                {
                    MostrarAdvertencia(
                        "Esta transacción debe administrarse " +
                        "desde su módulo correspondiente.");
                }

                return;
            }

            if (columna == colEditar.Name)
            {
                PrepararEdicion(transaccion);
            }
            else if (columna == colEliminar.Name)
            {
                await EliminarTransaccionAsync(transaccion);
            }
        }

        // Cargar los datos para editar
        private void PrepararEdicion(
            TransaccionDto transaccion)
        {
            idTransaccionEditando =
                transaccion.IdTransaccion;

            transaccionEditando = transaccion;

            textNombre.Text = transaccion.Nombre;

            cmbTipo.SelectedItem = transaccion.Tipo;

            nudMonto.Value = transaccion.Monto;

            dtpFecha.Value = transaccion.Fecha;

            cmbEstado.SelectedItem = transaccion.Estado;

            textDescripcion.Text =
                transaccion.Descripcion ?? "";

            // Seleccionar la cuenta correspondiente
            cmbCuenta.SelectedIndex = -1;

            if (transaccion.IdCuenta.HasValue)
            {
                cmbCuenta.SelectedValue =
                    transaccion.IdCuenta.Value;
            }

            // Cargar las categorías del tipo seleccionado
            FiltrarCategorias();

            if (transaccion.IdCategoria.HasValue)
            {
                cmbCatrgoria.SelectedValue =
                    transaccion.IdCategoria.Value;
            }

            lblNuevaTransaccion.Text =
                "Editar transacción";

            btnAgregar.Text =
                "Actualizar transacción";

            textNombre.Focus();
            textNombre.SelectAll();
        }

        // Eliminar una transacción
        private async Task EliminarTransaccionAsync(
            TransaccionDto transaccion)
        {
            DialogResult respuesta = MessageBox.Show(
                $"¿Deseas eliminar la transacción " +
                $"\"{transaccion.Nombre}\"?",
                "Eliminar transacción",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);

            if (respuesta != DialogResult.Yes)
                return;

            await EjecutarOperacionAsync(async () =>
            {
                await ApiClient.DeleteAsync(
                    $"{RutaApi}/{transaccion.IdTransaccion}");

                if (idTransaccionEditando ==
                    transaccion.IdTransaccion)
                {
                    LimpiarCampos();
                }

                MostrarInformacion(
                    "Transacción eliminada correctamente.");

                await CargarTransaccionesAsync();
            });
        }

        // Validar los campos
        private bool ValidarCampos()
        {
            if (string.IsNullOrWhiteSpace(textNombre.Text))
            {
                MostrarAdvertencia(
                    "Debes ingresar el nombre de la transacción.");

                textNombre.Focus();
                return false;
            }

            if (cmbTipo.SelectedItem?.ToString()
                is not ("Gasto" or "Ingreso"))
            {
                MostrarAdvertencia(
                    "Debes seleccionar el tipo de transacción.");

                cmbTipo.Focus();
                return false;
            }

            if (nudMonto.Value <= 0)
            {
                MostrarAdvertencia(
                    "El monto debe ser mayor que cero.");

                nudMonto.Focus();
                return false;
            }

            if (cmbCuenta.SelectedItem is not CuentaDto)
            {
                MostrarAdvertencia(
                    "Debes seleccionar una cuenta.");

                cmbCuenta.Focus();
                return false;
            }

            if (cmbCatrgoria.SelectedItem is not CategoriaDto)
            {
                MostrarAdvertencia(
                    "Debes seleccionar una categoría.");

                cmbCatrgoria.Focus();
                return false;
            }

            if (cmbEstado.SelectedItem?.ToString()
                is not ("Completada" or "Pendiente" or "Anulada"))
            {
                MostrarAdvertencia(
                    "Debes seleccionar un estado válido.");

                cmbEstado.Focus();
                return false;
            }

            return true;
        }

        // Limpiar los campos
        private void LimpiarCampos()
        {
            idTransaccionEditando = 0;

            transaccionEditando = null;

            textNombre.Clear();
            textDescripcion.Clear();

            cmbTipo.SelectedIndex = 0;

            nudMonto.Value = 0;

            cmbCuenta.SelectedIndex = -1;

            FiltrarCategorias();

            cmbCatrgoria.SelectedIndex = -1;

            cmbEstado.SelectedIndex = 0;

            dtpFecha.Value = DateTime.Today;

            lblNuevaTransaccion.Text =
                "Nueva Transacción";

            btnAgregar.Text =
                "+      Agregar transacción";

            dgvTransacciones.ClearSelection();
        }

        // Ejecutar operaciones y manejar errores
        private async Task EjecutarOperacionAsync(
            Func<Task> operacion)
        {
            if (procesando)
                return;

            try
            {
                CambiarEstadoProcesando(true);

                await operacion();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "BolsilloFeliz",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                CambiarEstadoProcesando(false);
            }

            if (!SesionUsuario.EstaAutenticado)
            {
                Close();
            }
        }

        // Deshabilitar controles durante una petición
        private void CambiarEstadoProcesando(bool estado)
        {
            procesando = estado;

            pnlFormulario.Enabled = !estado;

            dgvTransacciones.Enabled = !estado;

            pnlMenu.Enabled = !estado;

            btnCerrarSesion.Enabled = !estado;

            UseWaitCursor = estado;

            btnAgregar.Text = estado
                ? "Procesando..."
                : idTransaccionEditando == 0
                    ? "+      Agregar transacción"
                    : "Actualizar transacción";
        }

        // Cancelar edición con Escape
        private void FrmTransacciones_KeyDown(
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

        //// Regresar a categorías
        //private void btnCategorias_Click(
        //    object? sender, EventArgs e)
        //{
        //    Close();
        //}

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

        // Evitar cerrar durante una operación
        private void FrmTransacciones_FormClosing(
            object? sender, FormClosingEventArgs e)
        {
            if (procesando &&
                e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
            }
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

        //// Módulos pendientes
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
    }
}