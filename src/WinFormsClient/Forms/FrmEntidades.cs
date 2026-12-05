using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinFormsClient.Forms
{
    public partial class FrmEntidades : Form
    {
        private readonly HttpClient? _httpClient;
        private readonly List<EntidadItem> _entidades = new();
        private int _idEditando = 0;

        public FrmEntidades()
        {
            InitializeComponent();
        }

        public FrmEntidades(HttpClient httpClient) : this()
        {
            _httpClient = httpClient;
            Load += async (_, _) => await CargarEntidadesAsync();
        }

        private async Task CargarEntidadesAsync()
        {
            if (_httpClient is null) return;

            try
            {
                var lista = await _httpClient.GetFromJsonAsync<List<EntidadItem>>("api/entidades");
                _entidades.Clear();
                if (lista is not null)
                    _entidades.AddRange(lista);

                RefrescarTabla();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar entidades: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RefrescarTabla()
        {
            dgvEntidades.Rows.Clear();
            foreach (var item in _entidades)
            {
                var rowIndex = dgvEntidades.Rows.Add();
                var row = dgvEntidades.Rows[rowIndex];
                row.Tag = item.IdEntidad;
                row.Cells["colNombre"].Value = item.Nombre;
                row.Cells["colTipo"].Value = item.TipoEntidad;
                row.Cells["colIdentificacion"].Value = item.Identificacion;
                row.Cells["colTelefono"].Value = item.Telefono;
                row.Cells["colEmail"].Value = item.Email;
                row.Cells["colDireccion"].Value = item.Direccion;
            }
        }

        private async void btnAgregar_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("El nombre es obligatorio.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Focus();
                return;
            }

            if (cmbTipo.SelectedItem is null)
            {
                MessageBox.Show("Seleccione un tipo de entidad.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbTipo.Focus();
                return;
            }

            if (_httpClient is null)
            {
                MessageBox.Show("No hay conexión configurada con la API.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var dto = new EntidadItem
            {
                IdEntidad = _idEditando,
                Nombre = txtNombre.Text.Trim(),
                TipoEntidad = cmbTipo.SelectedItem.ToString()!,
                Identificacion = string.IsNullOrWhiteSpace(txtIdentificacion.Text) ? null : txtIdentificacion.Text.Trim(),
                Telefono = string.IsNullOrWhiteSpace(txtTelefono.Text) ? null : txtTelefono.Text.Trim(),
                Email = string.IsNullOrWhiteSpace(txtEmail.Text) ? null : txtEmail.Text.Trim(),
                Direccion = string.IsNullOrWhiteSpace(txtDireccion.Text) ? null : txtDireccion.Text.Trim()
            };

            try
            {
                HttpResponseMessage response = _idEditando == 0
                    ? await _httpClient.PostAsJsonAsync("api/entidades", dto)
                    : await _httpClient.PutAsJsonAsync($"api/entidades/{_idEditando}", dto);

                if (!response.IsSuccessStatusCode)
                {
                    var detalle = await response.Content.ReadAsStringAsync();
                    MessageBox.Show($"No se pudo guardar la entidad: {detalle}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                LimpiarFormulario();
                await CargarEntidadesAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLimpiar_Click(object? sender, EventArgs e)
        {
            LimpiarFormulario();
        }

        private void LimpiarFormulario()
        {
            _idEditando = 0;
            btnAgregar.Text = "Agregar";
            txtNombre.Clear();
            txtIdentificacion.Clear();
            txtEmail.Clear();
            txtTelefono.Clear();
            txtDireccion.Clear();
            cmbTipo.SelectedIndex = -1;
            txtNombre.Focus();
        }

        private async void dgvEntidades_CellContentClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var columnName = dgvEntidades.Columns[e.ColumnIndex].Name;
            if (dgvEntidades.Rows[e.RowIndex].Tag is not int idEntidad) return;

            if (columnName == "colEditar")
            {
                var item = _entidades.Find(x => x.IdEntidad == idEntidad);
                if (item is null) return;

                _idEditando = item.IdEntidad;
                txtNombre.Text = item.Nombre;
                cmbTipo.SelectedItem = item.TipoEntidad;
                txtIdentificacion.Text = item.Identificacion ?? string.Empty;
                txtTelefono.Text = item.Telefono ?? string.Empty;
                txtEmail.Text = item.Email ?? string.Empty;
                txtDireccion.Text = item.Direccion ?? string.Empty;
                btnAgregar.Text = "Actualizar";
            }
            else if (columnName == "colEliminar")
            {
                if (_httpClient is null) return;

                var confirm = MessageBox.Show("¿Seguro que deseas eliminar esta entidad?",
                    "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (confirm != DialogResult.Yes) return;

                try
                {
                    var response = await _httpClient.DeleteAsync($"api/entidades/{idEntidad}");
                    if (!response.IsSuccessStatusCode)
                    {
                        var detalle = await response.Content.ReadAsStringAsync();
                        MessageBox.Show($"No se pudo eliminar: {detalle}", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    await CargarEntidadesAsync();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al eliminar: {ex.Message}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void dgvEntidades_CellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
        {
            // Personalización opcional de celdas del DataGridView
        }

        private void btnCerrarSesion_Click(object? sender, EventArgs e)
        {
            Close();
        }

        private void btnMonedas_Click(object? sender, EventArgs e)
        {
            // Navegación a Monedas
        }

        private void btnAlertas_Click(object? sender, EventArgs e)
        {
            // Navegación a Alertas
        }

        private sealed class EntidadItem
        {
            public int IdEntidad { get; set; }
            public int IdUsuario { get; set; }
            public string Nombre { get; set; } = string.Empty;
            public string TipoEntidad { get; set; } = string.Empty;
            public string? Identificacion { get; set; }
            public string? Telefono { get; set; }
            public string? Email { get; set; }
            public string? Direccion { get; set; }
        }
    }
}