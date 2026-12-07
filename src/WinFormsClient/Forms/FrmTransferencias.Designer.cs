using System.Globalization;
using BolsilloFeliz.Application.DTOs;
using WinFormsClient.Helpers;
using WinFormsClient.Services;
#nullable enable
using Font = System.Drawing.Font;
namespace WinFormsClient.Forms
{
    public partial class FrmTransferencias : Form
    {
        private const string RutaApi = "api/Transferencias/detalle";
        private const string RutaCuentas = "api/Cuentas";

        private List<CuentaDto> cuentas = [];
        private int idTransferenciaEditando = 0;
        private int idTransaccionEditando = 0;
        private bool procesando = false;

        public FrmTransferencias()
        {
            InitializeComponent();

            Navegacion.Configurar(this);
            ConfigurarControles();
            ConfigurarEventos();
        }

        private void ConfigurarControles()
        {
            txtDescripcion.MaxLength = 250;

            cmbCuentaOrigen.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCuentaDestino.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            if (cmbEstado.Items.Count > 0)
                cmbEstado.SelectedIndex = 0;

            dtpFecha.Value = DateTime.Today;

            dgvTransferencias.AutoGenerateColumns = false;
            dgvTransferencias.AllowUserToAddRows = false;
            dgvTransferencias.AllowUserToDeleteRows = false;
            dgvTransferencias.ReadOnly = true;
            dgvTransferencias.MultiSelect = false;
            dgvTransferencias.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            AsegurarColumnasTabla();

            colEditar.Text = "Editar";
            colEditar.UseColumnTextForButtonValue = true;

            colEliminar.Text = "Eliminar";
            colEliminar.UseColumnTextForButtonValue = true;

            KeyPreview = true;
        }

        private void AsegurarColumnasTabla()
        {
            if (dgvTransferencias.Columns.Contains("colOrigen"))
                return;

            dgvTransferencias.Columns.Insert(0, new DataGridViewTextBoxColumn
            {
                Name = "colDescripcion",
                HeaderText = "Descripción",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                FillWeight = 24
            });
            dgvTransferencias.Columns.Insert(0, new DataGridViewTextBoxColumn
            {
                Name = "colEstado",
                HeaderText = "Estado",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                FillWeight = 13
            });
            dgvTransferencias.Columns.Insert(0, new DataGridViewTextBoxColumn
            {
                Name = "colFecha",
                HeaderText = "Fecha",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                FillWeight = 13
            });
            dgvTransferencias.Columns.Insert(0, new DataGridViewTextBoxColumn
            {
                Name = "colMonto",
                HeaderText = "Monto",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                FillWeight = 16
            });
            dgvTransferencias.Columns.Insert(0, new DataGridViewTextBoxColumn
            {
                Name = "colDestino",
                HeaderText = "Destino",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                FillWeight = 17
            });
            dgvTransferencias.Columns.Insert(0, new DataGridViewTextBoxColumn
            {
                Name = "colOrigen",
                HeaderText = "Origen",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                FillWeight = 17
            });
        }

        private void ConfigurarEventos()
        {
            Load += FrmTransferencias_Load;
            KeyDown += FrmTransferencias_KeyDown;
            FormClosing += FrmTransferencias_FormClosing;

            btnAgregar.Click += btnAgregar_Click;
            btnLimpiar.Click += btnLimpiar_Click;
            dgvTransferencias.CellContentClick += dgvTransferencias_CellContentClick;
        }

        private async void FrmTransferencias_Load(object? sender, EventArgs e)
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
                await CargarCuentasAsync();
                await CargarTransferenciasAsync();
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

        private async Task CargarCuentasAsync()
        {
            cuentas = await ApiClient.GetAsync<List<CuentaDto>>(RutaCuentas);

            cmbCuentaOrigen.DataSource = null;
            cmbCuentaOrigen.DisplayMember = nameof(CuentaDto.Nombre);
            cmbCuentaOrigen.ValueMember = nameof(CuentaDto.IdCuenta);
            cmbCuentaOrigen.DataSource = cuentas.ToList();

            cmbCuentaDestino.DataSource = null;
            cmbCuentaDestino.DisplayMember = nameof(CuentaDto.Nombre);
            cmbCuentaDestino.ValueMember = nameof(CuentaDto.IdCuenta);
            cmbCuentaDestino.DataSource = cuentas.ToList();

            if (cuentas.Count > 1)
                cmbCuentaDestino.SelectedIndex = 1;
        }

        private async Task CargarTransferenciasAsync()
        {
            var lista = await ApiClient.GetAsync<List<TransferenciaCompletaDto>>(RutaApi);

            dgvTransferencias.Rows.Clear();

            foreach (var t in lista)
            {
                string origen = cuentas.FirstOrDefault(c => c.IdCuenta == t.IdCuentaOrigen)?.Nombre ?? t.IdCuentaOrigen.ToString();
                string destino = cuentas.FirstOrDefault(c => c.IdCuenta == t.IdCuentaDestino)?.Nombre ?? t.IdCuentaDestino.ToString();

                int indice = dgvTransferencias.Rows.Add();
                DataGridViewRow fila = dgvTransferencias.Rows[indice];

                fila.Cells["colOrigen"].Value = origen;
                fila.Cells["colDestino"].Value = destino;
                fila.Cells["colMonto"].Value = $"RD$ {t.Monto:N2}";
                fila.Cells["colFecha"].Value = t.Fecha.ToString("dd/MM/yyyy");
                fila.Cells["colEstado"].Value = t.Estado;
                fila.Cells["colDescripcion"].Value = t.Descripcion ?? "";

                fila.Tag = t;
            }

            dgvTransferencias.ClearSelection();
        }

        private async void btnAgregar_Click(object? sender, EventArgs e)
        {
            if (procesando)
                return;

            if (!ValidarCampos(out decimal monto))
                return;

            var dto = new TransferenciaCompletaDto
            {
                IdTransferencia = idTransferenciaEditando,
                IdTransaccion = idTransaccionEditando,
                IdUsuario = SesionUsuario.IdUsuario,
                IdCuentaOrigen = (int)cmbCuentaOrigen.SelectedValue!,
                IdCuentaDestino = (int)cmbCuentaDestino.SelectedValue!,
                Monto = monto,
                Fecha = dtpFecha.Value.Date,
                Estado = cmbEstado.SelectedItem!.ToString()!,
                Descripcion = string.IsNullOrWhiteSpace(txtDescripcion.Text)
                    ? null
                    : txtDescripcion.Text.Trim()
            };

            bool editando = idTransferenciaEditando != 0;

            try
            {
                CambiarEstadoProcesando(true);

                if (editando)
                {
                    await ApiClient.PutAsync($"{RutaApi}/{dto.IdTransferencia}", dto);
                }
                else
                {
                    await ApiClient.PostAsync(RutaApi, dto);
                }

                LimpiarCampos();

                MostrarInformacion(
                    editando
                        ? "Transferencia actualizada correctamente."
                        : "Transferencia registrada correctamente.");

                await CargarTransferenciasAsync();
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
            txtMonto.Focus();
        }

        private async void dgvTransferencias_CellContentClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (procesando || e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            if (dgvTransferencias.Rows[e.RowIndex].Tag is not TransferenciaCompletaDto t)
                return;

            string columna = dgvTransferencias.Columns[e.ColumnIndex].Name;

            if (columna == colEditar.Name)
            {
                PrepararEdicion(t);
            }
            else if (columna == colEliminar.Name)
            {
                await EliminarTransferenciaAsync(t);
            }
        }

        private void PrepararEdicion(TransferenciaCompletaDto t)
        {
            idTransferenciaEditando = t.IdTransferencia;
            idTransaccionEditando = t.IdTransaccion;

            cmbCuentaOrigen.SelectedValue = t.IdCuentaOrigen;
            cmbCuentaDestino.SelectedValue = t.IdCuentaDestino;
            txtMonto.Text = t.Monto.ToString("0.00", CultureInfo.InvariantCulture);
            dtpFecha.Value = t.Fecha;
            cmbEstado.SelectedItem = t.Estado;
            txtDescripcion.Text = t.Descripcion ?? "";

            lblNuevaTransferencia.Text = "Editar transferencia";
            btnAgregar.Text = "Actualizar";

            txtMonto.Focus();
            txtMonto.SelectAll();
        }

        private async Task EliminarTransferenciaAsync(TransferenciaCompletaDto t)
        {
            DialogResult respuesta = MessageBox.Show(
                $"¿Deseas eliminar esta transferencia de RD$ {t.Monto:N2}?",
                "Eliminar transferencia",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);

            if (respuesta != DialogResult.Yes)
                return;

            try
            {
                CambiarEstadoProcesando(true);
                await ApiClient.DeleteAsync($"{RutaApi}/{t.IdTransferencia}");

                if (idTransferenciaEditando == t.IdTransferencia)
                    LimpiarCampos();

                MostrarInformacion("Transferencia eliminada correctamente.");
                await CargarTransferenciasAsync();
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

        private bool ValidarCampos(out decimal monto)
        {
            monto = 0;

            if (cmbCuentaOrigen.SelectedValue is null || cmbCuentaDestino.SelectedValue is null)
            {
                MostrarAdvertencia("Debes seleccionar la cuenta de origen y la de destino.");
                return false;
            }

            if ((int)cmbCuentaOrigen.SelectedValue == (int)cmbCuentaDestino.SelectedValue)
            {
                MostrarAdvertencia("La cuenta de origen y destino no pueden ser la misma.");
                cmbCuentaDestino.Focus();
                return false;
            }

            string textoMonto = txtMonto.Text.Trim().Replace(',', '.');
            if (!decimal.TryParse(textoMonto, NumberStyles.Number, CultureInfo.InvariantCulture, out monto) || monto <= 0)
            {
                MostrarAdvertencia("Debes ingresar un monto mayor que 0.");
                txtMonto.Focus();
                return false;
            }

            return true;
        }

        private void LimpiarCampos()
        {
            idTransferenciaEditando = 0;
            idTransaccionEditando = 0;

            txtMonto.Clear();
            txtDescripcion.Clear();
            dtpFecha.Value = DateTime.Today;

            if (cmbCuentaOrigen.Items.Count > 0)
                cmbCuentaOrigen.SelectedIndex = 0;

            if (cmbCuentaDestino.Items.Count > 1)
                cmbCuentaDestino.SelectedIndex = 1;

            if (cmbEstado.Items.Count > 0)
                cmbEstado.SelectedIndex = 0;

            lblNuevaTransferencia.Text = "Nueva transferencia";
            btnAgregar.Text = "+   Agregar transferencia";

            dgvTransferencias.ClearSelection();
        }

        private void FrmTransferencias_KeyDown(object? sender, KeyEventArgs e)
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

            cmbCuentaOrigen.Enabled = !estado;
            cmbCuentaDestino.Enabled = !estado;
            txtMonto.Enabled = !estado;
            dtpFecha.Enabled = !estado;
            cmbEstado.Enabled = !estado;
            txtDescripcion.Enabled = !estado;

            dgvTransferencias.Enabled = !estado;
            pnlMenu.Enabled = !estado;

            UseWaitCursor = estado;

            btnAgregar.Text = estado
                ? "Procesando..."
                : (idTransferenciaEditando == 0 ? "+   Agregar transferencia" : "Actualizar");
        }

        private void FrmTransferencias_FormClosing(object? sender, FormClosingEventArgs e)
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