using System.Globalization;
using BolsilloFeliz.Application.DTOs;
using WinFormsClient.Helpers;
using WinFormsClient.Services;

namespace WinFormsClient.Forms
{
    public partial class FrmDeudas : Form
    {
        private const string RutaApi = "api/Deudas";
        private const string RutaEntidades = "api/Entidades";

        private List<EntidadDto> entidades = [];
        private int idDeudaEditando = 0;
        private bool procesando = false;

        public FrmDeudas()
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

            dtpFechaDeuda.Value = DateTime.Today;

            dgvDeudas.AutoGenerateColumns = false;
            dgvDeudas.AllowUserToAddRows = false;
            dgvDeudas.AllowUserToDeleteRows = false;
            dgvDeudas.ReadOnly = true;
            dgvDeudas.MultiSelect = false;
            dgvDeudas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            AsegurarColumnasTabla();

            colEditar.Text = "Editar";
            colEditar.UseColumnTextForButtonValue = true;

            colEliminar.Text = "Eliminar";
            colEliminar.UseColumnTextForButtonValue = true;

            KeyPreview = true;
        }

        private void AsegurarColumnasTabla()
        {
            if (dgvDeudas.Columns.Contains("colNombre"))
                return;

            dgvDeudas.Columns.Insert(0, new DataGridViewTextBoxColumn
            {
                Name = "colEstado",
                HeaderText = "Estado",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                FillWeight = 13
            });
            dgvDeudas.Columns.Insert(0, new DataGridViewTextBoxColumn
            {
                Name = "colFecha",
                HeaderText = "Fecha",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                FillWeight = 14
            });
            dgvDeudas.Columns.Insert(0, new DataGridViewTextBoxColumn
            {
                Name = "colCuota",
                HeaderText = "Cuota",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                FillWeight = 15
            });
            dgvDeudas.Columns.Insert(0, new DataGridViewTextBoxColumn
            {
                Name = "colMonto",
                HeaderText = "Monto",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                FillWeight = 16
            });
            dgvDeudas.Columns.Insert(0, new DataGridViewTextBoxColumn
            {
                Name = "colEntidad",
                HeaderText = "Entidad",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                FillWeight = 20
            });
            dgvDeudas.Columns.Insert(0, new DataGridViewTextBoxColumn
            {
                Name = "colNombre",
                HeaderText = "Nombre",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                FillWeight = 22
            });
        }

        private void ConfigurarEventos()
        {
            Load += FrmDeudas_Load;
            KeyDown += FrmDeudas_KeyDown;
            FormClosing += FrmDeudas_FormClosing;

            btnAgregar.Click += btnAgregar_Click;
            btnLimpiar.Click += btnLimpiar_Click;
            dgvDeudas.CellContentClick += dgvDeudas_CellContentClick;
        }

        private async void FrmDeudas_Load(object? sender, EventArgs e)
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
                await CargarDeudasAsync();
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

        private async Task CargarDeudasAsync()
        {
            var lista = await ApiClient.GetAsync<List<DeudaDto>>(RutaApi);

            dgvDeudas.Rows.Clear();

            foreach (var d in lista)
            {
                string entidad = entidades.FirstOrDefault(e => e.IdEntidad == d.IdEntidad)?.Nombre ?? d.IdEntidad.ToString();

                int indice = dgvDeudas.Rows.Add();
                DataGridViewRow fila = dgvDeudas.Rows[indice];

                fila.Cells["colNombre"].Value = d.Nombre;
                fila.Cells["colEntidad"].Value = entidad;
                fila.Cells["colMonto"].Value = $"RD$ {d.MontoOriginal:N2}";
                fila.Cells["colCuota"].Value = d.CuotaMensual.HasValue ? $"RD$ {d.CuotaMensual.Value:N2}" : "-";
                fila.Cells["colFecha"].Value = d.FechaDeuda.ToString("dd/MM/yyyy");
                fila.Cells["colEstado"].Value = d.Estado;

                fila.Tag = d;
            }

            dgvDeudas.ClearSelection();
        }

        private async void btnAgregar_Click(object? sender, EventArgs e)
        {
            if (procesando)
                return;

            if (!ValidarCampos(out decimal montoOriginal, out decimal? cuotaMensual))
                return;

            var dto = new DeudaDto
            {
                IdDeuda = idDeudaEditando,
                IdUsuario = SesionUsuario.IdUsuario,
                IdEntidad = (int)cmbEntidad.SelectedValue!,
                Nombre = txtNombre.Text.Trim(),
                MontoOriginal = montoOriginal,
                CuotaMensual = cuotaMensual,
                FechaDeuda = DateOnly.FromDateTime(dtpFechaDeuda.Value.Date),
                FechaVencimiento = dtpFechaVencimiento.Checked
                    ? DateOnly.FromDateTime(dtpFechaVencimiento.Value.Date)
                    : null,
                Estado = cmbEstado.SelectedItem!.ToString()!,
                Descripcion = string.IsNullOrWhiteSpace(txtDescripcion.Text)
                    ? null
                    : txtDescripcion.Text.Trim()
            };

            bool editando = idDeudaEditando != 0;

            try
            {
                CambiarEstadoProcesando(true);

                if (editando)
                {
                    await ApiClient.PutAsync($"{RutaApi}/{dto.IdDeuda}", dto);
                }
                else
                {
                    await ApiClient.PostAsync(RutaApi, dto);
                }

                LimpiarCampos();

                MostrarInformacion(
                    editando
                        ? "Deuda actualizada correctamente."
                        : "Deuda agregada correctamente.");

                await CargarDeudasAsync();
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

        private async void dgvDeudas_CellContentClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (procesando || e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            if (dgvDeudas.Rows[e.RowIndex].Tag is not DeudaDto d)
                return;

            string columna = dgvDeudas.Columns[e.ColumnIndex].Name;

            if (columna == colEditar.Name)
            {
                PrepararEdicion(d);
            }
            else if (columna == colEliminar.Name)
            {
                await EliminarDeudaAsync(d);
            }
        }

        private void PrepararEdicion(DeudaDto d)
        {
            idDeudaEditando = d.IdDeuda;

            txtNombre.Text = d.Nombre;
            cmbEntidad.SelectedValue = d.IdEntidad;
            txtMontoOriginal.Text = d.MontoOriginal.ToString("0.00", CultureInfo.InvariantCulture);
            txtCuotaMensual.Text = d.CuotaMensual?.ToString("0.00", CultureInfo.InvariantCulture) ?? "";
            dtpFechaDeuda.Value = d.FechaDeuda.ToDateTime(TimeOnly.MinValue);

            if (d.FechaVencimiento.HasValue)
            {
                dtpFechaVencimiento.Checked = true;
                dtpFechaVencimiento.Value = d.FechaVencimiento.Value.ToDateTime(TimeOnly.MinValue);
            }
            else
            {
                dtpFechaVencimiento.Checked = false;
            }

            cmbEstado.SelectedItem = d.Estado;
            txtDescripcion.Text = d.Descripcion ?? "";

            lblNuevaDeuda.Text = "Editar deuda";
            btnAgregar.Text = "Actualizar";

            txtNombre.Focus();
            txtNombre.SelectAll();
        }

        private async Task EliminarDeudaAsync(DeudaDto d)
        {
            DialogResult respuesta = MessageBox.Show(
                $"¿Deseas eliminar la deuda \"{d.Nombre}\"?",
                "Eliminar deuda",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);

            if (respuesta != DialogResult.Yes)
                return;

            try
            {
                CambiarEstadoProcesando(true);
                await ApiClient.DeleteAsync($"{RutaApi}/{d.IdDeuda}");

                if (idDeudaEditando == d.IdDeuda)
                    LimpiarCampos();

                MostrarInformacion("Deuda eliminada correctamente.");
                await CargarDeudasAsync();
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
                MostrarAdvertencia("Debes ingresar el nombre de la deuda.");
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
            idDeudaEditando = 0;

            txtNombre.Clear();
            txtMontoOriginal.Clear();
            txtCuotaMensual.Clear();
            txtDescripcion.Clear();
            dtpFechaDeuda.Value = DateTime.Today;
            dtpFechaVencimiento.Checked = false;

            if (cmbEntidad.Items.Count > 0)
                cmbEntidad.SelectedIndex = 0;

            if (cmbEstado.Items.Count > 0)
                cmbEstado.SelectedIndex = 0;

            lblNuevaDeuda.Text = "Nueva deuda";
            btnAgregar.Text = "+   Agregar deuda";

            dgvDeudas.ClearSelection();
        }

        private void FrmDeudas_KeyDown(object? sender, KeyEventArgs e)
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
            dtpFechaDeuda.Enabled = !estado;
            dtpFechaVencimiento.Enabled = !estado;
            cmbEstado.Enabled = !estado;
            txtDescripcion.Enabled = !estado;

            dgvDeudas.Enabled = !estado;
            pnlMenu.Enabled = !estado;

            UseWaitCursor = estado;

            btnAgregar.Text = estado
                ? "Procesando..."
                : (idDeudaEditando == 0 ? "+   Agregar deuda" : "Actualizar");
        }

        private void FrmDeudas_FormClosing(object? sender, FormClosingEventArgs e)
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