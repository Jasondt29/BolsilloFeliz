using BolsilloFeliz.Application.DTOs;
using WinFormsClient.Helpers;
using WinFormsClient.Services;

namespace WinFormsClient.Forms
{
    public partial class FrmEntidades : Form
    {
        private const string RutaApi = "api/Entidades";

        private int idEntidadEditando = 0;

        private bool procesando = false;

        public FrmEntidades()
        {
            InitializeComponent();

            ConfigurarControles();
            ConfigurarEventos();
        }

        private void ConfigurarControles()
        {
            txtNombre.MaxLength = 150;
            txtIdentificacion.MaxLength = 30;
            txtTelefono.MaxLength = 20;
            txtEmail.MaxLength = 150;
            txtDireccion.MaxLength = 250;

            cmbTipo.DropDownStyle = ComboBoxStyle.DropDownList;
            if (cmbTipo.Items.Count > 0 && cmbTipo.SelectedIndex < 0)
            {
                cmbTipo.SelectedIndex = 0;
            }

            // Configuración de la tabla
            dgvEntidades.AutoGenerateColumns = false;
            dgvEntidades.AllowUserToAddRows = false;
            dgvEntidades.AllowUserToDeleteRows = false;
            dgvEntidades.ReadOnly = true;
            dgvEntidades.MultiSelect = false;
            dgvEntidades.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            AsegurarColumnasTabla();

            colEditar.Text = "Editar";
            colEditar.UseColumnTextForButtonValue = true;

            colEliminar.Text = "Eliminar";
            colEliminar.UseColumnTextForButtonValue = true;

            // Permitir cancelar la edición con Escape
            KeyPreview = true;
        }

        private void AsegurarColumnasTabla()
        {
            if (dgvEntidades.Columns.Contains("colNombre"))
                return;

            colNombre = new DataGridViewTextBoxColumn
            {
                Name = "colNombre",
                HeaderText = "Nombre",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                FillWeight = 22
            };
            colTipo = new DataGridViewTextBoxColumn
            {
                Name = "colTipo",
                HeaderText = "Tipo",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                FillWeight = 16
            };
            colIdentificacion = new DataGridViewTextBoxColumn
            {
                Name = "colIdentificacion",
                HeaderText = "Identificación",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                FillWeight = 15
            };
            colTelefono = new DataGridViewTextBoxColumn
            {
                Name = "colTelefono",
                HeaderText = "Teléfono",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                FillWeight = 13
            };
            colEmail = new DataGridViewTextBoxColumn
            {
                Name = "colEmail",
                HeaderText = "Correo",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                FillWeight = 17
            };
            colDireccion = new DataGridViewTextBoxColumn
            {
                Name = "colDireccion",
                HeaderText = "Dirección",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                FillWeight = 17
            };

            dgvEntidades.Columns.Insert(0, colDireccion);
            dgvEntidades.Columns.Insert(0, colEmail);
            dgvEntidades.Columns.Insert(0, colTelefono);
            dgvEntidades.Columns.Insert(0, colIdentificacion);
            dgvEntidades.Columns.Insert(0, colTipo);
            dgvEntidades.Columns.Insert(0, colNombre);
        }

        private void ConfigurarEventos()
        {
            // Nota: btnAgregar, btnLimpiar, btnCerrarSesion, btnMonedas, btnAlertas,
            // dgvEntidades.CellContentClick y CellPainting ya están enlazados en FrmEntidades.Designer.cs
            Load += FrmEntidades_Load;
            KeyDown += FrmEntidades_KeyDown;
            FormClosing += FrmEntidades_FormClosing;

            btnDashboard.Click += ModuloPendiente_Click;
            btnCuentas.Click += ModuloPendiente_Click;
            btnTransacciones.Click += ModuloPendiente_Click;
            btnCategorias.Click += btnCategorias_Click;
            btnPresupuestos.Click += ModuloPendiente_Click;
            btnAhorros.Click += ModuloPendiente_Click;
        }

        // Cargar el formulario
        private async void FrmEntidades_Load(object? sender, EventArgs e)
        {
            if (!SesionUsuario.EstaAutenticado)
            {
                MostrarAdvertencia("Debes iniciar sesión.");
                Close();
                return;
            }

            lblUsuario.Text = $"Hola, {SesionUsuario.NombreCompleto}";

            try
            {
                CambiarEstadoProcesando(true);
                await CargarEntidadesAsync();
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

        // Consultar entidades desde la API
        private async Task CargarEntidadesAsync()
        {
            var entidades = await ApiClient.GetAsync<List<EntidadDto>>(RutaApi);

            dgvEntidades.Rows.Clear();

            foreach (var entidad in entidades)
            {
                int indice = dgvEntidades.Rows.Add();
                DataGridViewRow fila = dgvEntidades.Rows[indice];

                fila.Cells["colNombre"].Value = entidad.Nombre;
                fila.Cells["colTipo"].Value = entidad.TipoEntidad;
                fila.Cells["colIdentificacion"].Value = entidad.Identificacion ?? "";
                fila.Cells["colTelefono"].Value = entidad.Telefono ?? "";
                fila.Cells["colEmail"].Value = entidad.Email ?? "";
                fila.Cells["colDireccion"].Value = entidad.Direccion ?? "";

                // Guardar el objeto completo en la fila
                fila.Tag = entidad;
            }

            dgvEntidades.ClearSelection();
        }

        // Agregar o actualizar una entidad
        private async void btnAgregar_Click(object? sender, EventArgs e)
        {
            if (procesando)
                return;

            if (!ValidarCampos())
                return;

            var entidad = new EntidadDto
            {
                IdEntidad = idEntidadEditando,
                IdUsuario = SesionUsuario.IdUsuario,
                Nombre = txtNombre.Text.Trim(),
                TipoEntidad = cmbTipo.SelectedItem!.ToString()!,
                Identificacion = string.IsNullOrWhiteSpace(txtIdentificacion.Text)
                    ? null
                    : txtIdentificacion.Text.Trim(),
                Telefono = string.IsNullOrWhiteSpace(txtTelefono.Text)
                    ? null
                    : txtTelefono.Text.Trim(),
                Email = string.IsNullOrWhiteSpace(txtEmail.Text)
                    ? null
                    : txtEmail.Text.Trim(),
                Direccion = string.IsNullOrWhiteSpace(txtDireccion.Text)
                    ? null
                    : txtDireccion.Text.Trim()
            };

            bool editando = idEntidadEditando != 0;

            try
            {
                CambiarEstadoProcesando(true);

                if (editando)
                {
                    await ApiClient.PutAsync($"{RutaApi}/{entidad.IdEntidad}", entidad);
                }
                else
                {
                    await ApiClient.PostAsync(RutaApi, entidad);
                }

                LimpiarCampos();

                MostrarInformacion(
                    editando
                        ? "Entidad actualizada correctamente."
                        : "Entidad agregada correctamente.");

                await CargarEntidadesAsync();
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

        private void btnLimpiar_Click(object? sender, EventArgs e)
        {
            if (procesando)
                return;

            LimpiarCampos();
            txtNombre.Focus();
        }

        // Detectar los botones de la tabla
        private async void dgvEntidades_CellContentClick(
            object? sender,
            DataGridViewCellEventArgs e)
        {
            if (procesando)
                return;

            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            DataGridViewRow fila = dgvEntidades.Rows[e.RowIndex];

            if (fila.Tag is not EntidadDto entidad)
                return;

            string columna = dgvEntidades.Columns[e.ColumnIndex].Name;

            if (columna == colEditar.Name)
            {
                PrepararEdicion(entidad);
            }
            else if (columna == colEliminar.Name)
            {
                await EliminarEntidadAsync(entidad);
            }
        }

        private void dgvEntidades_CellPainting(
            object? sender,
            DataGridViewCellPaintingEventArgs e)
        {
            // Personalización opcional de celdas del DataGridView
        }

        // Cargar los datos de la entidad para editarla
        private void PrepararEdicion(EntidadDto entidad)
        {
            idEntidadEditando = entidad.IdEntidad;

            txtNombre.Text = entidad.Nombre;
            txtIdentificacion.Text = entidad.Identificacion ?? "";
            txtTelefono.Text = entidad.Telefono ?? "";
            txtEmail.Text = entidad.Email ?? "";
            txtDireccion.Text = entidad.Direccion ?? "";

            cmbTipo.SelectedItem = entidad.TipoEntidad;
            if (cmbTipo.SelectedIndex < 0 && cmbTipo.Items.Count > 0)
            {
                cmbTipo.SelectedIndex = 0;
            }

            lblNuevaEntidad.Text = "Editar entidad";
            btnAgregar.Text = "Actualizar";

            txtNombre.Focus();
            txtNombre.SelectAll();
        }

        // Eliminar entidad mediante la API
        private async Task EliminarEntidadAsync(EntidadDto entidad)
        {
            DialogResult respuesta = MessageBox.Show(
                $"¿Deseas eliminar la entidad \"{entidad.Nombre}\"?",
                "Eliminar entidad",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);

            if (respuesta != DialogResult.Yes)
                return;

            try
            {
                CambiarEstadoProcesando(true);

                await ApiClient.DeleteAsync($"{RutaApi}/{entidad.IdEntidad}");

                if (idEntidadEditando == entidad.IdEntidad)
                {
                    LimpiarCampos();
                }

                MostrarInformacion("Entidad eliminada correctamente.");

                await CargarEntidadesAsync();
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
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MostrarAdvertencia("Debes ingresar el nombre de la entidad.");
                txtNombre.Focus();
                return false;
            }

            if (cmbTipo.SelectedItem is null)
            {
                MostrarAdvertencia("Debes seleccionar el tipo de entidad.");
                cmbTipo.Focus();
                return false;
            }

            return true;
        }

        // Limpiar campos y cancelar edición
        private void LimpiarCampos()
        {
            idEntidadEditando = 0;

            txtNombre.Clear();
            txtIdentificacion.Clear();
            txtTelefono.Clear();
            txtEmail.Clear();
            txtDireccion.Clear();

            if (cmbTipo.Items.Count > 0)
            {
                cmbTipo.SelectedIndex = 0;
            }

            lblNuevaEntidad.Text = "Nueva entidad";
            btnAgregar.Text = "Agregar";

            dgvEntidades.ClearSelection();
        }

        // Cancelar la edición presionando Escape
        private void FrmEntidades_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape && !procesando)
            {
                LimpiarCampos();
                txtNombre.Focus();

                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        // Habilitar o deshabilitar los controles
        private void CambiarEstadoProcesando(bool estado)
        {
            procesando = estado;

            btnAgregar.Enabled = !estado;
            btnLimpiar.Enabled = !estado;
            btnCerrarSesion.Enabled = !estado;

            txtNombre.Enabled = !estado;
            txtIdentificacion.Enabled = !estado;
            txtTelefono.Enabled = !estado;
            txtEmail.Enabled = !estado;
            txtDireccion.Enabled = !estado;
            cmbTipo.Enabled = !estado;

            dgvEntidades.Enabled = !estado;
            pnlMenu.Enabled = !estado;

            UseWaitCursor = estado;

            if (estado)
            {
                btnAgregar.Text = "Procesando...";
            }
            else
            {
                btnAgregar.Text = idEntidadEditando == 0 ? "Agregar" : "Actualizar";
            }
        }

        // Cerrar sesión
        private void btnCerrarSesion_Click(object? sender, EventArgs e)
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

        private void VerificarSesion()
        {
            if (!SesionUsuario.EstaAutenticado)
            {
                Close();
            }
        }

        private void FrmEntidades_FormClosing(object? sender, FormClosingEventArgs e)
        {
            if (procesando && e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
            }
        }

        private void btnCategorias_Click(object? sender, EventArgs e)
        {
            Close();
        }

        private void btnMonedas_Click(object? sender, EventArgs e)
        {
            ModuloPendiente_Click(sender, e);
        }

        private void btnAlertas_Click(object? sender, EventArgs e)
        {
            ModuloPendiente_Click(sender, e);
        }

        private void ModuloPendiente_Click(object? sender, EventArgs e)
        {
            if (sender is Button boton)
            {
                MostrarInformacion($"El módulo {boton.Text.Trim()} todavía no está disponible.");
            }
        }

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
    }
}