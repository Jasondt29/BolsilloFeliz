using System.Globalization;
using BolsilloFeliz.Application.DTOs;
using WinFormsClient.Helpers;
using WinFormsClient.Services;

namespace WinFormsClient.Forms
{
    public partial class FrmPresupuestos : Form
    {
        private const string RutaApi = "api/Presupuestos";
        private const string RutaCategorias = "api/Categorias";
        private const string RutaCuentas = "api/Cuentas";

        private List<CategoriaDto> categorias = [];
        private List<CuentaDto> cuentas = [];
        private int idPresupuestoEditando = 0;
        private bool procesando = false;

        public FrmPresupuestos()
        {
            InitializeComponent();

            ConfigurarControles();
            ConfigurarEventos();
        }

        private void ConfigurarControles()
        {
            txtNombre.MaxLength = 120;
            txtDescripcion.MaxLength = 250;

            cmbCategoria.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCuenta.DropDownStyle = ComboBoxStyle.DropDownList;

            dtpFechaInicio.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            dtpFechaFin.Value = dtpFechaInicio.Value.AddMonths(1).AddDays(-1);
            chkActivo.Checked = true;

            dgvPresupuestos.AutoGenerateColumns = false;
            dgvPresupuestos.AllowUserToAddRows = false;
            dgvPresupuestos.AllowUserToDeleteRows = false;
            dgvPresupuestos.ReadOnly = true;
            dgvPresupuestos.MultiSelect = false;
            dgvPresupuestos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            AsegurarColumnasTabla();

            colEditar.Text = "Editar";
            colEditar.UseColumnTextForButtonValue = true;

            colEliminar.Text = "Eliminar";
            colEliminar.UseColumnTextForButtonValue = true;

            KeyPreview = true;
        }

        private void AsegurarColumnasTabla()
        {
            if (dgvPresupuestos.Columns.Contains("colNombre"))
                return;

            dgvPresupuestos.Columns.Insert(0, new DataGridViewTextBoxColumn
            {
                Name = "colActivo",
                HeaderText = "Activo",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                FillWeight = 10
            });
            dgvPresupuestos.Columns.Insert(0, new DataGridViewTextBoxColumn
            {
                Name = "colPeriodo",
                HeaderText = "Periodo",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                FillWeight = 24
            });
            dgvPresupuestos.Columns.Insert(0, new DataGridViewTextBoxColumn
            {
                Name = "colMonto",
                HeaderText = "Monto",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                FillWeight = 18
            });
            dgvPresupuestos.Columns.Insert(0, new DataGridViewTextBoxColumn
            {
                Name = "colCategoria",
                HeaderText = "Categoría",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                FillWeight = 22
            });
            dgvPresupuestos.Columns.Insert(0, new DataGridViewTextBoxColumn
            {
                Name = "colNombre",
                HeaderText = "Nombre",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                FillWeight = 26
            });
        }

        private void ConfigurarEventos()
        {
            Load += FrmPresupuestos_Load;
            KeyDown += FrmPresupuestos_KeyDown;
            FormClosing += FrmPresupuestos_FormClosing;

            btnAgregar.Click += btnAgregar_Click;
            btnLimpiar.Click += btnLimpiar_Click;
            btnCerrarSesion.Click += btnCerrarSesion_Click;
            dgvPresupuestos.CellContentClick += dgvPresupuestos_CellContentClick;
        }

        private async void FrmPresupuestos_Load(object? sender, EventArgs e)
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
                await CargarCombosAsync();
                await CargarPresupuestosAsync();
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

        private async Task CargarCombosAsync()
        {
            categorias = await ApiClient.GetAsync<List<CategoriaDto>>(RutaCategorias);
            cuentas = await ApiClient.GetAsync<List<CuentaDto>>(RutaCuentas);

            cmbCategoria.DataSource = null;
            cmbCategoria.DisplayMember = nameof(CategoriaDto.Nombre);
            cmbCategoria.ValueMember = nameof(CategoriaDto.IdCategoria);
            cmbCategoria.DataSource = categorias;

            var opcionesCuenta = new List<CuentaOpcion>
            {
                new(0, "(Todas las cuentas)")
            };
            opcionesCuenta.AddRange(cuentas.Select(c => new CuentaOpcion(c.IdCuenta, c.Nombre)));

            cmbCuenta.DataSource = null;
            cmbCuenta.DisplayMember = nameof(CuentaOpcion.Nombre);
            cmbCuenta.ValueMember = nameof(CuentaOpcion.IdCuenta);
            cmbCuenta.DataSource = opcionesCuenta;
        }

        private async Task CargarPresupuestosAsync()
        {
            var presupuestos = await ApiClient.GetAsync<List<PresupuestoDto>>(RutaApi);

            dgvPresupuestos.Rows.Clear();

            foreach (var p in presupuestos)
            {
                var categoria = categorias.FirstOrDefault(c => c.IdCategoria == p.IdCategoria);
                int indice = dgvPresupuestos.Rows.Add();
                DataGridViewRow fila = dgvPresupuestos.Rows[indice];

                fila.Cells["colNombre"].Value = p.Nombre;
                fila.Cells["colCategoria"].Value = categoria?.Nombre ?? p.IdCategoria.ToString();
                fila.Cells["colMonto"].Value = $"RD$ {p.Monto:N2}";
                fila.Cells["colPeriodo"].Value = $"{p.FechaInicio:dd/MM} - {p.FechaFin:dd/MM/yyyy}";
                fila.Cells["colActivo"].Value = p.Estado ? "Sí" : "No";

                fila.Tag = p;
            }

            dgvPresupuestos.ClearSelection();
        }

        private async void btnAgregar_Click(object? sender, EventArgs e)
        {
            if (procesando)
                return;

            if (!ValidarCampos(out decimal monto))
                return;

            int idCuentaSeleccionada = cmbCuenta.SelectedValue is int idc ? idc : 0;

            var presupuesto = new PresupuestoDto
            {
                IdPresupuesto = idPresupuestoEditando,
                IdUsuario = SesionUsuario.IdUsuario,
                IdCategoria = (int)cmbCategoria.SelectedValue!,
                IdCuenta = idCuentaSeleccionada > 0 ? idCuentaSeleccionada : null,
                Nombre = txtNombre.Text.Trim(),
                Monto = monto,
                FechaInicio = DateOnly.FromDateTime(dtpFechaInicio.Value.Date),
                FechaFin = DateOnly.FromDateTime(dtpFechaFin.Value.Date),
                Descripcion = string.IsNullOrWhiteSpace(txtDescripcion.Text)
                    ? null
                    : txtDescripcion.Text.Trim(),
                Estado = chkActivo.Checked
            };

            bool editando = idPresupuestoEditando != 0;

            try
            {
                CambiarEstadoProcesando(true);

                if (editando)
                {
                    await ApiClient.PutAsync($"{RutaApi}/{presupuesto.IdPresupuesto}", presupuesto);
                }
                else
                {
                    await ApiClient.PostAsync(RutaApi, presupuesto);
                }

                LimpiarCampos();

                MostrarInformacion(
                    editando
                        ? "Presupuesto actualizado correctamente."
                        : "Presupuesto agregado correctamente.");

                await CargarPresupuestosAsync();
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

        private async void dgvPresupuestos_CellContentClick(
            object? sender,
            DataGridViewCellEventArgs e)
        {
            if (procesando || e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            DataGridViewRow fila = dgvPresupuestos.Rows[e.RowIndex];
            if (fila.Tag is not PresupuestoDto presupuesto)
                return;

            string columna = dgvPresupuestos.Columns[e.ColumnIndex].Name;

            if (columna == colEditar.Name)
            {
                PrepararEdicion(presupuesto);
            }
            else if (columna == colEliminar.Name)
            {
                await EliminarPresupuestoAsync(presupuesto);
            }
        }

        private void PrepararEdicion(PresupuestoDto p)
        {
            idPresupuestoEditando = p.IdPresupuesto;

            txtNombre.Text = p.Nombre;
            cmbCategoria.SelectedValue = p.IdCategoria;
            cmbCuenta.SelectedValue = p.IdCuenta ?? 0;
            txtMonto.Text = p.Monto.ToString("0.00", CultureInfo.InvariantCulture);
            dtpFechaInicio.Value = p.FechaInicio.ToDateTime(TimeOnly.MinValue);
            dtpFechaFin.Value = p.FechaFin.ToDateTime(TimeOnly.MinValue);
            txtDescripcion.Text = p.Descripcion ?? "";
            chkActivo.Checked = p.Estado;

            lblNuevoPresupuesto.Text = "Editar presupuesto";
            btnAgregar.Text = "Actualizar";

            txtNombre.Focus();
            txtNombre.SelectAll();
        }

        private async Task EliminarPresupuestoAsync(PresupuestoDto p)
        {
            DialogResult respuesta = MessageBox.Show(
                $"¿Deseas eliminar el presupuesto \"{p.Nombre}\"?",
                "Eliminar presupuesto",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);

            if (respuesta != DialogResult.Yes)
                return;

            try
            {
                CambiarEstadoProcesando(true);

                await ApiClient.DeleteAsync($"{RutaApi}/{p.IdPresupuesto}");

                if (idPresupuestoEditando == p.IdPresupuesto)
                    LimpiarCampos();

                MostrarInformacion("Presupuesto eliminado correctamente.");
                await CargarPresupuestosAsync();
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

        private bool ValidarCampos(out decimal monto)
        {
            monto = 0;

            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MostrarAdvertencia("Debes ingresar el nombre del presupuesto.");
                txtNombre.Focus();
                return false;
            }

            if (cmbCategoria.SelectedValue is null)
            {
                MostrarAdvertencia("Debes seleccionar una categoría.");
                cmbCategoria.Focus();
                return false;
            }

            string textoMonto = txtMonto.Text.Trim().Replace(',', '.');
            if (!decimal.TryParse(textoMonto, NumberStyles.Number, CultureInfo.InvariantCulture, out monto) || monto <= 0)
            {
                MostrarAdvertencia("Debes ingresar un monto mayor que 0.");
                txtMonto.Focus();
                return false;
            }

            if (dtpFechaFin.Value.Date < dtpFechaInicio.Value.Date)
            {
                MostrarAdvertencia("La fecha fin no puede ser menor que la fecha inicio.");
                dtpFechaFin.Focus();
                return false;
            }

            return true;
        }

        private void LimpiarCampos()
        {
            idPresupuestoEditando = 0;

            txtNombre.Clear();
            txtMonto.Clear();
            txtDescripcion.Clear();
            chkActivo.Checked = true;

            if (cmbCategoria.Items.Count > 0)
                cmbCategoria.SelectedIndex = 0;

            if (cmbCuenta.Items.Count > 0)
                cmbCuenta.SelectedIndex = 0;

            dtpFechaInicio.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            dtpFechaFin.Value = dtpFechaInicio.Value.AddMonths(1).AddDays(-1);

            lblNuevoPresupuesto.Text = "Nuevo presupuesto";
            btnAgregar.Text = "+   Agregar presupuesto";

            dgvPresupuestos.ClearSelection();
        }

        private void FrmPresupuestos_KeyDown(object? sender, KeyEventArgs e)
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
            cmbCategoria.Enabled = !estado;
            cmbCuenta.Enabled = !estado;
            txtMonto.Enabled = !estado;
            dtpFechaInicio.Enabled = !estado;
            dtpFechaFin.Enabled = !estado;
            txtDescripcion.Enabled = !estado;
            chkActivo.Enabled = !estado;

            dgvPresupuestos.Enabled = !estado;
            pnlMenu.Enabled = !estado;

            UseWaitCursor = estado;

            btnAgregar.Text = estado
                ? "Procesando..."
                : (idPresupuestoEditando == 0 ? "+   Agregar presupuesto" : "Actualizar");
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

        private void FrmPresupuestos_FormClosing(object? sender, FormClosingEventArgs e)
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

        private sealed record CuentaOpcion(int IdCuenta, string Nombre);
    }
}