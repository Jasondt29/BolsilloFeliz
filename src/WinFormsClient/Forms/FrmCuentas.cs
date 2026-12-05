using System.Globalization;
using BolsilloFeliz.Application.DTOs;
using WinFormsClient.Helpers;
using WinFormsClient.Services;

namespace WinFormsClient.Forms
{
    public partial class FrmCuentas : Form
    {
        private const string RutaApi = "api/Cuentas";
        private const string RutaMonedas = "api/Monedas";

        private static readonly string[] TiposPermitidos =
        [
            "Efectivo",
            "Banco",
            "Ahorro",
            "Tarjeta de credito",
            "Inversion",
            "Otro"
        ];

        private List<MonedaDto> monedas = [];
        private int idCuentaEditando = 0;
        private bool procesando = false;

        public FrmCuentas()
        {
            InitializeComponent();

            ConfigurarControles();
            ConfigurarEventos();
        }

        private void ConfigurarControles()
        {
            txtNombre.MaxLength = 100;
            txtDescripcion.MaxLength = 250;

            cmbTipo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTipo.Items.Clear();
            cmbTipo.Items.AddRange(TiposPermitidos);
            cmbTipo.SelectedIndex = 0;

            cmbMoneda.DropDownStyle = ComboBoxStyle.DropDownList;

            dgvCuentas.AutoGenerateColumns = false;
            dgvCuentas.AllowUserToAddRows = false;
            dgvCuentas.AllowUserToDeleteRows = false;
            dgvCuentas.ReadOnly = true;
            dgvCuentas.MultiSelect = false;
            dgvCuentas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            AsegurarColumnasTabla();

            colEditar.Text = "Editar";
            colEditar.UseColumnTextForButtonValue = true;

            colEliminar.Text = "Eliminar";
            colEliminar.UseColumnTextForButtonValue = true;

            KeyPreview = true;
        }

        private void AsegurarColumnasTabla()
        {
            if (dgvCuentas.Columns.Contains("colNombre"))
                return;

            var colNombre = new DataGridViewTextBoxColumn
            {
                Name = "colNombre",
                HeaderText = "Nombre",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                FillWeight = 24
            };
            var colTipo = new DataGridViewTextBoxColumn
            {
                Name = "colTipo",
                HeaderText = "Tipo",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                FillWeight = 16
            };
            var colMoneda = new DataGridViewTextBoxColumn
            {
                Name = "colMoneda",
                HeaderText = "Moneda",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                FillWeight = 12
            };
            var colSaldo = new DataGridViewTextBoxColumn
            {
                Name = "colSaldoInicial",
                HeaderText = "Saldo inicial",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                FillWeight = 18
            };
            var colDescripcion = new DataGridViewTextBoxColumn
            {
                Name = "colDescripcion",
                HeaderText = "Descripción",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                FillWeight = 30
            };

            dgvCuentas.Columns.Insert(0, colDescripcion);
            dgvCuentas.Columns.Insert(0, colSaldo);
            dgvCuentas.Columns.Insert(0, colMoneda);
            dgvCuentas.Columns.Insert(0, colTipo);
            dgvCuentas.Columns.Insert(0, colNombre);
        }

        private void ConfigurarEventos()
        {
            Load += FrmCuentas_Load;
            KeyDown += FrmCuentas_KeyDown;
            FormClosing += FrmCuentas_FormClosing;

            btnAgregar.Click += btnAgregar_Click;
            btnLimpiar.Click += btnLimpiar_Click;
            btnCerrarSesion.Click += btnCerrarSesion_Click;
            dgvCuentas.CellContentClick += dgvCuentas_CellContentClick;
        }

        private async void FrmCuentas_Load(object? sender, EventArgs e)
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
                await CargarMonedasAsync();
                await CargarCuentasAsync();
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

        private async Task CargarMonedasAsync()
        {
            var lista = await ApiClient.GetAsync<List<MonedaDto>>(RutaMonedas);
            monedas = lista.Where(m => m.Activa).ToList();

            cmbMoneda.DataSource = null;
            cmbMoneda.DisplayMember = nameof(MonedaDto.Codigo);
            cmbMoneda.ValueMember = nameof(MonedaDto.IdMoneda);
            cmbMoneda.DataSource = monedas;
        }

        private async Task CargarCuentasAsync()
        {
            var cuentas = await ApiClient.GetAsync<List<CuentaDto>>(RutaApi);

            dgvCuentas.Rows.Clear();

            foreach (var cuenta in cuentas)
            {
                var moneda = monedas.FirstOrDefault(m => m.IdMoneda == cuenta.IdMoneda);
                string codigoMoneda = moneda?.Codigo ?? cuenta.IdMoneda.ToString();
                string simbolo = moneda?.Simbolo ?? "";

                int indice = dgvCuentas.Rows.Add();
                DataGridViewRow fila = dgvCuentas.Rows[indice];

                fila.Cells["colNombre"].Value = cuenta.Nombre;
                fila.Cells["colTipo"].Value = cuenta.Tipo;
                fila.Cells["colMoneda"].Value = codigoMoneda;
                fila.Cells["colSaldoInicial"].Value = $"{simbolo} {cuenta.SaldoInicial:N2}".Trim();
                fila.Cells["colDescripcion"].Value = cuenta.Descripcion ?? "";

                fila.Tag = cuenta;
            }

            dgvCuentas.ClearSelection();
        }

        private async void btnAgregar_Click(object? sender, EventArgs e)
        {
            if (procesando)
                return;

            if (!ValidarCampos(out decimal saldoInicial))
                return;

            var cuenta = new CuentaDto
            {
                IdCuenta = idCuentaEditando,
                IdUsuario = SesionUsuario.IdUsuario,
                IdMoneda = (int)cmbMoneda.SelectedValue!,
                Nombre = txtNombre.Text.Trim(),
                Tipo = cmbTipo.SelectedItem!.ToString()!,
                SaldoInicial = saldoInicial,
                Descripcion = string.IsNullOrWhiteSpace(txtDescripcion.Text)
                    ? null
                    : txtDescripcion.Text.Trim()
            };

            bool editando = idCuentaEditando != 0;

            try
            {
                CambiarEstadoProcesando(true);

                if (editando)
                {
                    await ApiClient.PutAsync($"{RutaApi}/{cuenta.IdCuenta}", cuenta);
                }
                else
                {
                    await ApiClient.PostAsync(RutaApi, cuenta);
                }

                LimpiarCampos();

                MostrarInformacion(
                    editando
                        ? "Cuenta actualizada correctamente."
                        : "Cuenta agregada correctamente.");

                await CargarCuentasAsync();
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

        private async void dgvCuentas_CellContentClick(
            object? sender,
            DataGridViewCellEventArgs e)
        {
            if (procesando || e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            DataGridViewRow fila = dgvCuentas.Rows[e.RowIndex];
            if (fila.Tag is not CuentaDto cuenta)
                return;

            string columna = dgvCuentas.Columns[e.ColumnIndex].Name;

            if (columna == colEditar.Name)
            {
                PrepararEdicion(cuenta);
            }
            else if (columna == colEliminar.Name)
            {
                await EliminarCuentaAsync(cuenta);
            }
        }

        private void PrepararEdicion(CuentaDto cuenta)
        {
            idCuentaEditando = cuenta.IdCuenta;

            txtNombre.Text = cuenta.Nombre;
            cmbTipo.SelectedItem = cuenta.Tipo;
            cmbMoneda.SelectedValue = cuenta.IdMoneda;
            txtSaldoInicial.Text = cuenta.SaldoInicial.ToString("0.00", CultureInfo.InvariantCulture);
            txtDescripcion.Text = cuenta.Descripcion ?? "";

            lblNuevaCuenta.Text = "Editar cuenta";
            btnAgregar.Text = "Actualizar";

            txtNombre.Focus();
            txtNombre.SelectAll();
        }

        private async Task EliminarCuentaAsync(CuentaDto cuenta)
        {
            DialogResult respuesta = MessageBox.Show(
                $"¿Deseas eliminar la cuenta \"{cuenta.Nombre}\"?",
                "Eliminar cuenta",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);

            if (respuesta != DialogResult.Yes)
                return;

            try
            {
                CambiarEstadoProcesando(true);

                await ApiClient.DeleteAsync($"{RutaApi}/{cuenta.IdCuenta}");

                if (idCuentaEditando == cuenta.IdCuenta)
                    LimpiarCampos();

                MostrarInformacion("Cuenta eliminada correctamente.");
                await CargarCuentasAsync();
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

        private bool ValidarCampos(out decimal saldoInicial)
        {
            saldoInicial = 0;

            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MostrarAdvertencia("Debes ingresar el nombre de la cuenta.");
                txtNombre.Focus();
                return false;
            }

            if (cmbTipo.SelectedItem is null)
            {
                MostrarAdvertencia("Debes seleccionar el tipo de cuenta.");
                cmbTipo.Focus();
                return false;
            }

            if (cmbMoneda.SelectedValue is null)
            {
                MostrarAdvertencia("Debes seleccionar una moneda.");
                cmbMoneda.Focus();
                return false;
            }

            string textoSaldo = txtSaldoInicial.Text.Trim().Replace(',', '.');
            if (!decimal.TryParse(textoSaldo, NumberStyles.Number, CultureInfo.InvariantCulture, out saldoInicial))
            {
                MostrarAdvertencia("Debes ingresar un saldo inicial válido.");
                txtSaldoInicial.Focus();
                return false;
            }

            return true;
        }

        private void LimpiarCampos()
        {
            idCuentaEditando = 0;

            txtNombre.Clear();
            txtSaldoInicial.Clear();
            txtDescripcion.Clear();

            if (cmbTipo.Items.Count > 0)
                cmbTipo.SelectedIndex = 0;

            if (cmbMoneda.Items.Count > 0)
                cmbMoneda.SelectedIndex = 0;

            lblNuevaCuenta.Text = "Nueva cuenta";
            btnAgregar.Text = "Agregar";

            dgvCuentas.ClearSelection();
        }

        private void FrmCuentas_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape && !procesando)
            {
                LimpiarCampos();
                txtNombre.Focus();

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
            cmbTipo.Enabled = !estado;
            cmbMoneda.Enabled = !estado;
            txtSaldoInicial.Enabled = !estado;
            txtDescripcion.Enabled = !estado;

            dgvCuentas.Enabled = !estado;
            pnlMenu.Enabled = !estado;

            UseWaitCursor = estado;

            btnAgregar.Text = estado
                ? "Procesando..."
                : (idCuentaEditando == 0 ? "Agregar" : "Actualizar");
        }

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
                Close();
        }

        private void FrmCuentas_FormClosing(object? sender, FormClosingEventArgs e)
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