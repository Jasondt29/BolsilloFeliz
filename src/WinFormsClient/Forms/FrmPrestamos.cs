using System.Globalization;
using BolsilloFeliz.Application.DTOs;
using WinFormsClient.Helpers;
using WinFormsClient.Services;

namespace WinFormsClient.Forms
{
    public partial class FrmPrestamos : Form
    {
        private const string RutaApi = "api/Prestamos";
        private const string RutaEntidades = "api/Entidades";

        private List<EntidadDto> entidades = [];
        private int idPrestamoEditando = 0;
        private bool procesando = false;

        public FrmPrestamos()
        {
            InitializeComponent();

            Navegacion.Configurar(this);
            ConfigurarControles();
            ConfigurarEventos();
        }

        private void ConfigurarControles()
        {
            txtNombre.MaxLength = 120;
            txtDescripcion.MaxLength = 250;

            cmbEntidad.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            if (cmbEstado.Items.Count > 0)
                cmbEstado.SelectedIndex = 0;

            dtpFechaPrestamo.Value = DateTime.Today;

            dgvPrestamos.AutoGenerateColumns = false;
            dgvPrestamos.AllowUserToAddRows = false;
            dgvPrestamos.AllowUserToDeleteRows = false;
            dgvPrestamos.ReadOnly = true;
            dgvPrestamos.MultiSelect = false;
            dgvPrestamos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            AsegurarColumnasTabla();

            colEditar.Text = "Editar";
            colEditar.UseColumnTextForButtonValue = true;

            colEliminar.Text = "Eliminar";
            colEliminar.UseColumnTextForButtonValue = true;

            KeyPreview = true;
        }

        private void AsegurarColumnasTabla()
        {
            if (dgvPrestamos.Columns.Contains("colNombre"))
                return;

            dgvPrestamos.Columns.Insert(0, new DataGridViewTextBoxColumn
            {
                Name = "colEstado",
                HeaderText = "Estado",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                FillWeight = 13
            });
            dgvPrestamos.Columns.Insert(0, new DataGridViewTextBoxColumn
            {
                Name = "colFecha",
                HeaderText = "Fecha",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                FillWeight = 14
            });
            dgvPrestamos.Columns.Insert(0, new DataGridViewTextBoxColumn
            {
                Name = "colCuota",
                HeaderText = "Cuota",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                FillWeight = 15
            });
            dgvPrestamos.Columns.Insert(0, new DataGridViewTextBoxColumn
            {
                Name = "colMonto",
                HeaderText = "Monto",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                FillWeight = 16
            });
            dgvPrestamos.Columns.Insert(0, new DataGridViewTextBoxColumn
            {
                Name = "colEntidad",
                HeaderText = "Entidad",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                FillWeight = 20
            });
            dgvPrestamos.Columns.Insert(0, new DataGridViewTextBoxColumn
            {
                Name = "colNombre",
                HeaderText = "Nombre",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                FillWeight = 22
            });
        }

        private void ConfigurarEventos()
        {
            Load += FrmPrestamos_Load;
            KeyDown += FrmPrestamos_KeyDown;
            FormClosing += FrmPrestamos_FormClosing;

            btnAgregar.Click += btnAgregar_Click;
            btnLimpiar.Click += btnLimpiar_Click;
            dgvPrestamos.CellContentClick += dgvPrestamos_CellContentClick;
        }

        private async void FrmPrestamos_Load(object? sender, EventArgs e)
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
                await CargarPrestamosAsync();
            }
            catch (Exception ex)
            {
                ManejarError(ex);
            }
            finally
            {
                CambiarEstadoProcesando(false);
            }
        }

        private async Task CargarEntidadesAsync()
        {
            entidades = await ApiClient.GetAsync<List<EntidadDto>>(RutaEntidades);

            cmbEntidad.DataSource = null;
            cmbEntidad.DisplayMember = nameof(EntidadDto.Nombre);
            cmbEntidad.ValueMember = nameof(EntidadDto.IdEntidad);
            cmbEntidad.DataSource = entidades;
        }

        private async Task CargarPrestamosAsync()
        {
            var lista = await ApiClient.GetAsync<List<PrestamoDto>>(RutaApi);

            dgvPrestamos.Rows.Clear();

            foreach (var p in lista)
            {
                string entidad = entidades.FirstOrDefault(e => e.IdEntidad == p.IdEntidad)?.Nombre ?? p.IdEntidad.ToString();

                int indice = dgvPrestamos.Rows.Add();
                DataGridViewRow fila = dgvPrestamos.Rows[indice];

                fila.Cells["colNombre"].Value = p.Nombre;
                fila.Cells["colEntidad"].Value = entidad;
                fila.Cells["colMonto"].Value = $"RD$ {p.MontoOriginal:N2}";
                fila.Cells["colCuota"].Value = p.CuotaMensual.HasValue ? $"RD$ {p.CuotaMensual.Value:N2}" : "-";
                fila.Cells["colFecha"].Value = p.FechaPrestamo.ToString("dd/MM/yyyy");
                fila.Cells["colEstado"].Value = p.Estado;

                fila.Tag = p;
            }

            dgvPrestamos.ClearSelection();
        }

        private async void btnAgregar_Click(object? sender, EventArgs e)
        {
            if (procesando)
                return;

            if (!ValidarCampos(out decimal montoOriginal, out decimal? cuotaMensual))
                return;

            var dto = new PrestamoDto
            {
                IdPrestamo = idPrestamoEditando,
                IdUsuario = SesionUsuario.IdUsuario,
                IdEntidad = (int)cmbEntidad.SelectedValue!,
                Nombre = txtNombre.Text.Trim(),
                MontoOriginal = montoOriginal,
                CuotaMensual = cuotaMensual,
                FechaPrestamo = DateOnly.FromDateTime(dtpFechaPrestamo.Value.Date),
                FechaVencimiento = dtpFechaVencimiento.Checked
                    ? DateOnly.FromDateTime(dtpFechaVencimiento.Value.Date)
                    : null,
                Estado = cmbEstado.SelectedItem!.ToString()!,
                Descripcion = string.IsNullOrWhiteSpace(txtDescripcion.Text)
                    ? null
                    : txtDescripcion.Text.Trim()
            };

            bool editando = idPrestamoEditando != 0;

            try
            {
                CambiarEstadoProcesando(true);

                if (editando)
                {
                    await ApiClient.PutAsync($"{RutaApi}/{dto.IdPrestamo}", dto);
                }
                else
                {
                    await ApiClient.PostAsync(RutaApi, dto);
                }

                LimpiarCampos();

                MostrarInformacion(
                    editando
                        ? "Préstamo actualizado correctamente."
                        : "Préstamo agregado correctamente.");

                await CargarPrestamosAsync();
            }
            catch (Exception ex)
            {
                ManejarError(ex);
            }
            finally
            {
                CambiarEstadoProcesando(false);
            }
        }

        private void btnLimpiar_Click(object? sender, EventArgs e)
        {
            if (procesando)
                return;

            LimpiarCampos();
            txtNombre.Focus();
        }

        private async void dgvPrestamos_CellContentClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (procesando || e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            if (dgvPrestamos.Rows[e.RowIndex].Tag is not PrestamoDto p)
                return;

            string columna = dgvPrestamos.Columns[e.ColumnIndex].Name;

            if (columna == colEditar.Name)
            {
                PrepararEdicion(p);
            }
            else if (columna == colEliminar.Name)
            {
                await EliminarPrestamoAsync(p);
            }
        }

        private void PrepararEdicion(PrestamoDto p)
        {
            idPrestamoEditando = p.IdPrestamo;

            txtNombre.Text = p.Nombre;
            cmbEntidad.SelectedValue = p.IdEntidad;
            txtMontoOriginal.Text = p.MontoOriginal.ToString("0.00", CultureInfo.InvariantCulture);
            txtCuotaMensual.Text = p.CuotaMensual?.ToString("0.00", CultureInfo.InvariantCulture) ?? "";
            dtpFechaPrestamo.Value = p.FechaPrestamo.ToDateTime(TimeOnly.MinValue);

            if (p.FechaVencimiento.HasValue)
            {
                dtpFechaVencimiento.Checked = true;
                dtpFechaVencimiento.Value = p.FechaVencimiento.Value.ToDateTime(TimeOnly.MinValue);
            }
            else
            {
                dtpFechaVencimiento.Checked = false;
            }

            cmbEstado.SelectedItem = p.Estado;
            txtDescripcion.Text = p.Descripcion ?? "";

            lblNuevoPrestamo.Text = "Editar préstamo";
            btnAgregar.Text = "Actualizar";

            txtNombre.Focus();
            txtNombre.SelectAll();
        }

        private async Task EliminarPrestamoAsync(PrestamoDto p)
        {
            DialogResult respuesta = MessageBox.Show(
                $"¿Deseas eliminar el préstamo \"{p.Nombre}\"?",
                "Eliminar préstamo",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);

            if (respuesta != DialogResult.Yes)
                return;

            try
            {
                CambiarEstadoProcesando(true);
                await ApiClient.DeleteAsync($"{RutaApi}/{p.IdPrestamo}");

                if (idPrestamoEditando == p.IdPrestamo)
                    LimpiarCampos();

                MostrarInformacion("Préstamo eliminado correctamente.");
                await CargarPrestamosAsync();
            }
            catch (Exception ex)
            {
                ManejarError(ex);
            }
            finally
            {
                CambiarEstadoProcesando(false);
            }
        }

        private bool ValidarCampos(out decimal montoOriginal, out decimal? cuotaMensual)
        {
            montoOriginal = 0;
            cuotaMensual = null;

            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MostrarAdvertencia("Debes ingresar el nombre del préstamo.");
                txtNombre.Focus();
                return false;
            }

            if (cmbEntidad.SelectedValue is null)
            {
                MostrarAdvertencia("Debes seleccionar una entidad.");
                cmbEntidad.Focus();
                return false;
            }

            string textoMonto = txtMontoOriginal.Text.Trim().Replace(',', '.');
            if (!decimal.TryParse(textoMonto, NumberStyles.Number, CultureInfo.InvariantCulture, out montoOriginal) || montoOriginal <= 0)
            {
                MostrarAdvertencia("Debes ingresar un monto mayor que 0.");
                txtMontoOriginal.Focus();
                return false;
            }

            if (!string.IsNullOrWhiteSpace(txtCuotaMensual.Text))
            {
                string textoCuota = txtCuotaMensual.Text.Trim().Replace(',', '.');
                if (!decimal.TryParse(textoCuota, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal cuota) || cuota <= 0)
                {
                    MostrarAdvertencia("La cuota mensual debe ser un número válido mayor que 0.");
                    txtCuotaMensual.Focus();
                    return false;
                }
                cuotaMensual = cuota;
            }

            return true;
        }

        private void LimpiarCampos()
        {
            idPrestamoEditando = 0;

            txtNombre.Clear();
            txtMontoOriginal.Clear();
            txtCuotaMensual.Clear();
            txtDescripcion.Clear();
            dtpFechaPrestamo.Value = DateTime.Today;
            dtpFechaVencimiento.Checked = false;

            if (cmbEntidad.Items.Count > 0)
                cmbEntidad.SelectedIndex = 0;

            if (cmbEstado.Items.Count > 0)
                cmbEstado.SelectedIndex = 0;

            lblNuevoPrestamo.Text = "Nuevo préstamo";
            btnAgregar.Text = "+   Agregar préstamo";

            dgvPrestamos.ClearSelection();
        }

        private void FrmPrestamos_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape && !procesando)
            {
                LimpiarCampos();
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        private void CambiarEstadoProcesando(bool estado)
        {
            procesando = estado;

            btnAgregar.Enabled = !estado;
            btnLimpiar.Enabled = !estado;
            btnCerrarSesion.Enabled = !estado;

            txtNombre.Enabled = !estado;
            cmbEntidad.Enabled = !estado;
            txtMontoOriginal.Enabled = !estado;
            txtCuotaMensual.Enabled = !estado;
            dtpFechaPrestamo.Enabled = !estado;
            dtpFechaVencimiento.Enabled = !estado;
            cmbEstado.Enabled = !estado;
            txtDescripcion.Enabled = !estado;

            dgvPrestamos.Enabled = !estado;
            pnlMenu.Enabled = !estado;

            UseWaitCursor = estado;

            btnAgregar.Text = estado
                ? "Procesando..."
                : (idPrestamoEditando == 0 ? "+   Agregar préstamo" : "Actualizar");
        }

        private void FrmPrestamos_FormClosing(object? sender, FormClosingEventArgs e)
        {
            if (procesando && e.CloseReason == CloseReason.UserClosing)
                e.Cancel = true;
        }

        private void ManejarError(Exception ex)
        {
            MessageBox.Show(ex.Message, "BolsilloFeliz", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void MostrarAdvertencia(string mensaje)
        {
            MessageBox.Show(mensaje, "BolsilloFeliz", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void MostrarInformacion(string mensaje)
        {
            MessageBox.Show(mensaje, "BolsilloFeliz", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}