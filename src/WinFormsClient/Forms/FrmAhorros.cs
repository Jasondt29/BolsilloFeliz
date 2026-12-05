using System.Globalization;
using BolsilloFeliz.Application.DTOs;
using WinFormsClient.Helpers;
using WinFormsClient.Services;

namespace WinFormsClient.Forms
{
    public partial class FrmAhorros : Form
    {
        private const string RutaMetas = "api/MetasAhorros";
        private const string RutaAportes = "api/AportesAhorros";
        private const string RutaMonedas = "api/Monedas";
        private const string RutaCuentas = "api/Cuentas";

        private List<MonedaDto> monedas = [];
        private List<CuentaDto> cuentas = [];
        private List<MetaAhorroDto> metas = [];
        private List<AporteAhorroDto> aportes = [];

        private int idMetaEditando = 0;
        private int idMetaSeleccionada = 0;
        private bool procesando = false;

        public FrmAhorros()
        {
            InitializeComponent();

            ConfigurarControles();
            ConfigurarEventos();
        }

        private void ConfigurarControles()
        {
            txtNombre.MaxLength = 120;
            txtDescripcion.MaxLength = 250;

            cmbMoneda.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            if (cmbEstado.Items.Count > 0)
                cmbEstado.SelectedIndex = 0;

            dgvMetas.AutoGenerateColumns = false;
            dgvMetas.AllowUserToAddRows = false;
            dgvMetas.AllowUserToDeleteRows = false;
            dgvMetas.ReadOnly = true;
            dgvMetas.MultiSelect = false;
            dgvMetas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            dgvAportes.AutoGenerateColumns = false;
            dgvAportes.AllowUserToAddRows = false;
            dgvAportes.AllowUserToDeleteRows = false;
            dgvAportes.ReadOnly = true;
            dgvAportes.MultiSelect = false;
            dgvAportes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            AsegurarColumnasTablas();

            colEditar.Text = "Editar";
            colEditar.UseColumnTextForButtonValue = true;
            colEliminar.Text = "Eliminar";
            colEliminar.UseColumnTextForButtonValue = true;

            colEditarAporte.Text = "Editar";
            colEditarAporte.UseColumnTextForButtonValue = true;
            colEliminarAporte.Text = "Eliminar";
            colEliminarAporte.UseColumnTextForButtonValue = true;

            KeyPreview = true;
        }

        private void AsegurarColumnasTablas()
        {
            if (!dgvMetas.Columns.Contains("colNombre"))
            {
                dgvMetas.Columns.Insert(0, new DataGridViewTextBoxColumn
                {
                    Name = "colEstado",
                    HeaderText = "Estado",
                    AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                    FillWeight = 13
                });
                dgvMetas.Columns.Insert(0, new DataGridViewTextBoxColumn
                {
                    Name = "colFechaObjetivo",
                    HeaderText = "Fecha objetivo",
                    AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                    FillWeight = 15
                });
                dgvMetas.Columns.Insert(0, new DataGridViewTextBoxColumn
                {
                    Name = "colProgreso",
                    HeaderText = "Progreso",
                    AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                    FillWeight = 12
                });
                dgvMetas.Columns.Insert(0, new DataGridViewTextBoxColumn
                {
                    Name = "colAhorrado",
                    HeaderText = "Ahorrado",
                    AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                    FillWeight = 18
                });
                dgvMetas.Columns.Insert(0, new DataGridViewTextBoxColumn
                {
                    Name = "colObjetivo",
                    HeaderText = "Objetivo",
                    AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                    FillWeight = 18
                });
                dgvMetas.Columns.Insert(0, new DataGridViewTextBoxColumn
                {
                    Name = "colNombre",
                    HeaderText = "Nombre",
                    AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                    FillWeight = 24
                });
            }

            if (!dgvAportes.Columns.Contains("colFechaAporte"))
            {
                dgvAportes.Columns.Insert(0, new DataGridViewTextBoxColumn
                {
                    Name = "colNotaAporte",
                    HeaderText = "Descripción",
                    AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                    FillWeight = 50
                });
                dgvAportes.Columns.Insert(0, new DataGridViewTextBoxColumn
                {
                    Name = "colMontoAporte",
                    HeaderText = "Monto",
                    AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                    FillWeight = 25
                });
                dgvAportes.Columns.Insert(0, new DataGridViewTextBoxColumn
                {
                    Name = "colFechaAporte",
                    HeaderText = "Fecha",
                    AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                    FillWeight = 25
                });
            }
        }

        private void ConfigurarEventos()
        {
            Load += FrmAhorros_Load;
            KeyDown += FrmAhorros_KeyDown;
            FormClosing += FrmAhorros_FormClosing;

            btnAgregar.Click += btnAgregar_Click;
            btnLimpiar.Click += btnLimpiar_Click;
            btnRegistrarAporte.Click += btnRegistrarAporte_Click;
            btnCerrarSesion.Click += btnCerrarSesion_Click;

            dgvMetas.CellContentClick += dgvMetas_CellContentClick;
            dgvMetas.SelectionChanged += dgvMetas_SelectionChanged;
            dgvAportes.CellContentClick += dgvAportes_CellContentClick;
        }

        private async void FrmAhorros_Load(object? sender, EventArgs e)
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
                await CargarCatalogosAsync();
                await CargarDatosAsync();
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

        private async Task CargarCatalogosAsync()
        {
            var listaMonedas = await ApiClient.GetAsync<List<MonedaDto>>(RutaMonedas);
            monedas = listaMonedas.Where(m => m.Activa).ToList();
            cuentas = await ApiClient.GetAsync<List<CuentaDto>>(RutaCuentas);

            cmbMoneda.DataSource = null;
            cmbMoneda.DisplayMember = nameof(MonedaDto.Codigo);
            cmbMoneda.ValueMember = nameof(MonedaDto.IdMoneda);
            cmbMoneda.DataSource = monedas;
        }

        private async Task CargarDatosAsync()
        {
            metas = await ApiClient.GetAsync<List<MetaAhorroDto>>(RutaMetas);
            aportes = await ApiClient.GetAsync<List<AporteAhorroDto>>(RutaAportes);

            RefrescarTablaMetas();
            RefrescarTablaAportes();
        }

        private void RefrescarTablaMetas()
        {
            dgvMetas.Rows.Clear();

            foreach (var meta in metas)
            {
                var moneda = monedas.FirstOrDefault(m => m.IdMoneda == meta.IdMoneda);
                string simbolo = moneda?.Simbolo ?? "RD$";

                decimal ahorrado = aportes
                    .Where(a => a.IdMetaAhorro == meta.IdMetaAhorro)
                    .Sum(a => a.Monto);

                int porcentaje = meta.MontoObjetivo > 0
                    ? (int)Math.Min(100, Math.Round((ahorrado / meta.MontoObjetivo) * 100m))
                    : 0;

                int indice = dgvMetas.Rows.Add();
                DataGridViewRow fila = dgvMetas.Rows[indice];

                fila.Cells["colNombre"].Value = meta.Nombre;
                fila.Cells["colObjetivo"].Value = $"{simbolo} {meta.MontoObjetivo:N2}";
                fila.Cells["colAhorrado"].Value = $"{simbolo} {ahorrado:N2}";
                fila.Cells["colProgreso"].Value = $"{porcentaje}%";
                fila.Cells["colFechaObjetivo"].Value = meta.FechaObjetivo?.ToString("dd/MM/yyyy") ?? "Sin fecha";
                fila.Cells["colEstado"].Value = meta.Estado ? "En curso" : "Cerrada";

                fila.Tag = meta;
            }

            if (dgvMetas.Rows.Count > 0)
            {
                int idx = metas.FindIndex(m => m.IdMetaAhorro == idMetaSeleccionada);
                if (idx < 0) idx = 0;

                dgvMetas.Rows[idx].Selected = true;
                idMetaSeleccionada = metas[idx].IdMetaAhorro;
            }
            else
            {
                idMetaSeleccionada = 0;
            }
        }

        private void RefrescarTablaAportes()
        {
            dgvAportes.Rows.Clear();

            var metaActual = metas.FirstOrDefault(m => m.IdMetaAhorro == idMetaSeleccionada);
            if (metaActual is null)
            {
                lblAportesTitulo.Text = "Aportes del ahorro seleccionado";
                return;
            }

            lblAportesTitulo.Text = $"Aportes de: {metaActual.Nombre}";

            var moneda = monedas.FirstOrDefault(m => m.IdMoneda == metaActual.IdMoneda);
            string simbolo = moneda?.Simbolo ?? "RD$";

            var aportesMeta = aportes
                .Where(a => a.IdMetaAhorro == metaActual.IdMetaAhorro)
                .OrderByDescending(a => a.Fecha)
                .ToList();

            foreach (var aporte in aportesMeta)
            {
                int indice = dgvAportes.Rows.Add();
                DataGridViewRow fila = dgvAportes.Rows[indice];

                fila.Cells["colFechaAporte"].Value = aporte.Fecha.ToString("dd/MM/yyyy");
                fila.Cells["colMontoAporte"].Value = $"{simbolo} {aporte.Monto:N2}";
                fila.Cells["colNotaAporte"].Value = aporte.Nota ?? "";

                fila.Tag = aporte;
            }

            dgvAportes.ClearSelection();
        }

        private void dgvMetas_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvMetas.SelectedRows.Count == 0)
                return;

            if (dgvMetas.SelectedRows[0].Tag is MetaAhorroDto meta)
            {
                idMetaSeleccionada = meta.IdMetaAhorro;
                RefrescarTablaAportes();
            }
        }

        private async void btnAgregar_Click(object? sender, EventArgs e)
        {
            if (procesando)
                return;

            if (!ValidarCamposMeta(out decimal montoObjetivo))
                return;

            var metaExistente = metas.FirstOrDefault(m => m.IdMetaAhorro == idMetaEditando);

            var meta = new MetaAhorroDto
            {
                IdMetaAhorro = idMetaEditando,
                IdUsuario = SesionUsuario.IdUsuario,
                IdMoneda = (int)cmbMoneda.SelectedValue!,
                Nombre = txtNombre.Text.Trim(),
                MontoObjetivo = montoObjetivo,
                FechaInicio = metaExistente?.FechaInicio ?? DateOnly.FromDateTime(DateTime.Today),
                FechaObjetivo = dtpFechaObjetivo.Checked
                    ? DateOnly.FromDateTime(dtpFechaObjetivo.Value.Date)
                    : null,
                Descripcion = string.IsNullOrWhiteSpace(txtDescripcion.Text)
                    ? null
                    : txtDescripcion.Text.Trim(),
                Estado = cmbEstado.SelectedIndex == 0
            };

            bool editando = idMetaEditando != 0;

            try
            {
                CambiarEstadoProcesando(true);

                if (editando)
                {
                    await ApiClient.PutAsync($"{RutaMetas}/{meta.IdMetaAhorro}", meta);
                }
                else
                {
                    await ApiClient.PostAsync(RutaMetas, meta);
                }

                LimpiarCampos();

                MostrarInformacion(
                    editando
                        ? "Meta de ahorro actualizada correctamente."
                        : "Meta de ahorro agregada correctamente.");

                await CargarDatosAsync();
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

        private async void dgvMetas_CellContentClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (procesando || e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            if (dgvMetas.Rows[e.RowIndex].Tag is not MetaAhorroDto meta)
                return;

            string columna = dgvMetas.Columns[e.ColumnIndex].Name;

            if (columna == colEditar.Name)
            {
                PrepararEdicionMeta(meta);
            }
            else if (columna == colEliminar.Name)
            {
                await EliminarMetaAsync(meta);
            }
        }

        private void PrepararEdicionMeta(MetaAhorroDto meta)
        {
            idMetaEditando = meta.IdMetaAhorro;

            decimal ahorrado = aportes
                .Where(a => a.IdMetaAhorro == meta.IdMetaAhorro)
                .Sum(a => a.Monto);

            txtNombre.Text = meta.Nombre;
            cmbMoneda.SelectedValue = meta.IdMoneda;
            txtMontoObjetivo.Text = meta.MontoObjetivo.ToString("0.00", CultureInfo.InvariantCulture);
            txtAhorrado.Text = ahorrado.ToString("0.00", CultureInfo.InvariantCulture);
            txtDescripcion.Text = meta.Descripcion ?? "";
            cmbEstado.SelectedIndex = meta.Estado ? 0 : 1;

            if (meta.FechaObjetivo.HasValue)
            {
                dtpFechaObjetivo.Checked = true;
                dtpFechaObjetivo.Value = meta.FechaObjetivo.Value.ToDateTime(TimeOnly.MinValue);
            }
            else
            {
                dtpFechaObjetivo.Checked = false;
            }

            lblNuevoAhorro.Text = "Editar ahorro";
            btnAgregar.Text = "Actualizar";

            txtNombre.Focus();
            txtNombre.SelectAll();
        }

        private async Task EliminarMetaAsync(MetaAhorroDto meta)
        {
            DialogResult respuesta = MessageBox.Show(
                $"¿Deseas eliminar la meta \"{meta.Nombre}\"?",
                "Eliminar meta de ahorro",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);

            if (respuesta != DialogResult.Yes)
                return;

            try
            {
                CambiarEstadoProcesando(true);

                await ApiClient.DeleteAsync($"{RutaMetas}/{meta.IdMetaAhorro}");

                if (idMetaEditando == meta.IdMetaAhorro)
                    LimpiarCampos();

                MostrarInformacion("Meta de ahorro eliminada correctamente.");
                await CargarDatosAsync();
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

        private async void btnRegistrarAporte_Click(object? sender, EventArgs e)
        {
            if (procesando)
                return;

            if (idMetaSeleccionada <= 0)
            {
                MostrarAdvertencia("Primero debes seleccionar una meta de ahorro.");
                return;
            }

            await AbrirDialogoAporteAsync(null);
        }

        private async void dgvAportes_CellContentClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (procesando || e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            if (dgvAportes.Rows[e.RowIndex].Tag is not AporteAhorroDto aporte)
                return;

            string columna = dgvAportes.Columns[e.ColumnIndex].Name;

            if (columna == colEditarAporte.Name)
            {
                await AbrirDialogoAporteAsync(aporte);
            }
            else if (columna == colEliminarAporte.Name)
            {
                await EliminarAporteAsync(aporte);
            }
        }

        private async Task AbrirDialogoAporteAsync(AporteAhorroDto? aporteExistente)
        {
            using var frm = new Form
            {
                Text = aporteExistente is null ? "Registrar aporte" : "Editar aporte",
                Size = new Size(400, 290),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = Color.FromArgb(226, 245, 235)
            };

            var lblCta = new Label { Text = "Cuenta (opcional):", Location = new Point(20, 20), AutoSize = true };
            var cmbCta = new ComboBox
            {
                Location = new Point(150, 16),
                Size = new Size(210, 26),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            var opcionesCuentas = new List<CuentaOpcion> { new(0, "(Sin cuenta)") };
            opcionesCuentas.AddRange(cuentas.Select(c => new CuentaOpcion(c.IdCuenta, c.Nombre)));
            cmbCta.DisplayMember = nameof(CuentaOpcion.Nombre);
            cmbCta.ValueMember = nameof(CuentaOpcion.IdCuenta);
            cmbCta.DataSource = opcionesCuentas;
            cmbCta.SelectedValue = aporteExistente?.IdCuenta ?? 0;

            var lblMnt = new Label { Text = "Monto:", Location = new Point(20, 60), AutoSize = true };
            var txtMnt = new TextBox
            {
                Location = new Point(150, 56),
                Size = new Size(210, 26),
                Text = aporteExistente?.Monto.ToString("0.00", CultureInfo.InvariantCulture) ?? ""
            };

            var lblFec = new Label { Text = "Fecha:", Location = new Point(20, 100), AutoSize = true };
            var dtpFec = new DateTimePicker
            {
                Location = new Point(150, 96),
                Size = new Size(210, 26),
                Format = DateTimePickerFormat.Short,
                Value = aporteExistente is not null
                    ? aporteExistente.Fecha.ToDateTime(TimeOnly.MinValue)
                    : DateTime.Today
            };

            var lblNot = new Label { Text = "Descripción:", Location = new Point(20, 140), AutoSize = true };
            var txtNot = new TextBox
            {
                Location = new Point(150, 136),
                Size = new Size(210, 26),
                MaxLength = 250,
                Text = aporteExistente?.Nota ?? ""
            };

            var btnGuardar = new Button
            {
                Text = "Guardar",
                BackColor = Color.FromArgb(0, 107, 40),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Location = new Point(150, 190),
                Size = new Size(100, 34)
            };
            btnGuardar.FlatAppearance.BorderSize = 0;

            var btnCancelar = new Button
            {
                Text = "Cancelar",
                BackColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Location = new Point(260, 190),
                Size = new Size(100, 34),
                DialogResult = DialogResult.Cancel
            };

            btnGuardar.Click += (_, _) =>
            {
                string txt = txtMnt.Text.Trim().Replace(',', '.');
                if (!decimal.TryParse(txt, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal m) || m <= 0)
                {
                    MostrarAdvertencia("Ingresa un monto válido mayor que 0.");
                    return;
                }
                frm.Tag = m;
                frm.DialogResult = DialogResult.OK;
                frm.Close();
            };

            frm.Controls.AddRange([lblCta, cmbCta, lblMnt, txtMnt, lblFec, dtpFec, lblNot, txtNot, btnGuardar, btnCancelar]);
            frm.AcceptButton = btnGuardar;
            frm.CancelButton = btnCancelar;

            if (frm.ShowDialog(this) != DialogResult.OK || frm.Tag is not decimal montoAporte)
                return;

            int idCta = cmbCta.SelectedValue is int c ? c : 0;

            var dto = new AporteAhorroDto
            {
                IdAporteAhorro = aporteExistente?.IdAporteAhorro ?? 0,
                IdUsuario = SesionUsuario.IdUsuario,
                IdMetaAhorro = aporteExistente?.IdMetaAhorro ?? idMetaSeleccionada,
                IdCuenta = idCta > 0 ? idCta : null,
                Monto = montoAporte,
                Fecha = DateOnly.FromDateTime(dtpFec.Value.Date),
                Nota = string.IsNullOrWhiteSpace(txtNot.Text) ? null : txtNot.Text.Trim()
            };

            try
            {
                CambiarEstadoProcesando(true);

                if (aporteExistente is null)
                {
                    await ApiClient.PostAsync(RutaAportes, dto);
                    MostrarInformacion("Aporte registrado correctamente.");
                }
                else
                {
                    await ApiClient.PutAsync($"{RutaAportes}/{dto.IdAporteAhorro}", dto);
                    MostrarInformacion("Aporte actualizado correctamente.");
                }

                await CargarDatosAsync();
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

        private async Task EliminarAporteAsync(AporteAhorroDto aporte)
        {
            DialogResult respuesta = MessageBox.Show(
                $"¿Deseas eliminar este aporte de {aporte.Monto:N2}?",
                "Eliminar aporte",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);

            if (respuesta != DialogResult.Yes)
                return;

            try
            {
                CambiarEstadoProcesando(true);
                await ApiClient.DeleteAsync($"{RutaAportes}/{aporte.IdAporteAhorro}");
                MostrarInformacion("Aporte eliminado correctamente.");
                await CargarDatosAsync();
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

        private bool ValidarCamposMeta(out decimal montoObjetivo)
        {
            montoObjetivo = 0;

            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MostrarAdvertencia("Debes ingresar el nombre de la meta.");
                txtNombre.Focus();
                return false;
            }

            if (cmbMoneda.SelectedValue is null)
            {
                MostrarAdvertencia("Debes seleccionar una moneda.");
                cmbMoneda.Focus();
                return false;
            }

            string textoObj = txtMontoObjetivo.Text.Trim().Replace(',', '.');
            if (!decimal.TryParse(textoObj, NumberStyles.Number, CultureInfo.InvariantCulture, out montoObjetivo) || montoObjetivo <= 0)
            {
                MostrarAdvertencia("Debes ingresar un monto objetivo mayor que 0.");
                txtMontoObjetivo.Focus();
                return false;
            }

            return true;
        }

        private void LimpiarCampos()
        {
            idMetaEditando = 0;

            txtNombre.Clear();
            txtMontoObjetivo.Clear();
            txtAhorrado.Text = "0.00";
            txtDescripcion.Clear();
            dtpFechaObjetivo.Checked = false;

            if (cmbMoneda.Items.Count > 0)
                cmbMoneda.SelectedIndex = 0;

            if (cmbEstado.Items.Count > 0)
                cmbEstado.SelectedIndex = 0;

            lblNuevoAhorro.Text = "Nuevo ahorro";
            btnAgregar.Text = "+   Agregar ahorro";

            dgvMetas.ClearSelection();
        }

        private void FrmAhorros_KeyDown(object? sender, KeyEventArgs e)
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
            btnRegistrarAporte.Enabled = !estado;
            btnCerrarSesion.Enabled = !estado;

            txtNombre.Enabled = !estado;
            cmbMoneda.Enabled = !estado;
            txtMontoObjetivo.Enabled = !estado;
            dtpFechaObjetivo.Enabled = !estado;
            cmbEstado.Enabled = !estado;
            txtDescripcion.Enabled = !estado;

            dgvMetas.Enabled = !estado;
            dgvAportes.Enabled = !estado;
            pnlMenu.Enabled = !estado;

            UseWaitCursor = estado;

            btnAgregar.Text = estado
                ? "Procesando..."
                : (idMetaEditando == 0 ? "+   Agregar ahorro" : "Actualizar");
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

        private void FrmAhorros_FormClosing(object? sender, FormClosingEventArgs e)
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