using BolsilloFeliz.Application.DTOs;
using WinFormsClient.Helpers;
using WinFormsClient.Services;

namespace WinFormsClient.Forms
{
    public partial class FrmInicio : Form
    {
        private const string RutaApi = "api/Dashboard?semanas=8";

        public FrmInicio()
        {
            InitializeComponent();

            Navegacion.Configurar(this);
            ConfigurarTablas();

            Load += FrmInicio_Load;
        }

        private void ConfigurarTablas()
        {
            dgvSaldos.AutoGenerateColumns = false;
            dgvSaldos.Columns.Clear();
            dgvSaldos.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colCuenta",
                HeaderText = "Cuenta",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                FillWeight = 35
            });
            dgvSaldos.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colTipo",
                HeaderText = "Tipo",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                FillWeight = 25
            });
            dgvSaldos.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colMoneda",
                HeaderText = "Moneda",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                FillWeight = 15
            });
            dgvSaldos.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colSaldo",
                HeaderText = "Saldo actual",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                FillWeight = 25
            });

            dgvUltimas.AutoGenerateColumns = false;
            dgvUltimas.Columns.Clear();
            dgvUltimas.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colFecha",
                HeaderText = "Fecha",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                FillWeight = 18
            });
            dgvUltimas.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colNombre",
                HeaderText = "Concepto",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                FillWeight = 30
            });
            dgvUltimas.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colTipoMov",
                HeaderText = "Tipo",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                FillWeight = 18
            });
            dgvUltimas.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colCuentaMov",
                HeaderText = "Cuenta",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                FillWeight = 18
            });
            dgvUltimas.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colMonto",
                HeaderText = "Monto",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                FillWeight = 16
            });
        }

        private async void FrmInicio_Load(object? sender, EventArgs e)
        {
            if (!SesionUsuario.EstaAutenticado)
            {
                Close();
                return;
            }

            lblUsuario.Text = $"Hola, {SesionUsuario.NombreCompleto}";

            try
            {
                UseWaitCursor = true;
                var dashboard = await ApiClient.GetAsync<DashboardDto>(RutaApi);
                MostrarDashboard(dashboard);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "BolsilloFeliz", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                UseWaitCursor = false;
            }
        }

        private void MostrarDashboard(DashboardDto dashboard)
        {
            decimal totalSaldo = dashboard.Saldos.Sum(s => s.Saldo);
            decimal totalIngresos = dashboard.Semanas.Sum(s => s.Ingresos);
            decimal totalGastos = dashboard.Semanas.Sum(s => s.Gastos);

            lblValorSaldo.Text = $"RD$ {totalSaldo:N2}";
            lblValorIngresos.Text = $"RD$ {totalIngresos:N2}";
            lblValorGastos.Text = $"RD$ {totalGastos:N2}";

            dgvSaldos.Rows.Clear();
            foreach (var s in dashboard.Saldos)
            {
                int idx = dgvSaldos.Rows.Add();
                var row = dgvSaldos.Rows[idx];
                row.Cells["colCuenta"].Value = s.Nombre;
                row.Cells["colTipo"].Value = s.Tipo;
                row.Cells["colMoneda"].Value = s.CodigoMoneda;
                row.Cells["colSaldo"].Value = $"{s.SimboloMoneda} {s.Saldo:N2}".Trim();
            }
            dgvSaldos.ClearSelection();

            dgvUltimas.Rows.Clear();
            foreach (var m in dashboard.Ultimas)
            {
                int idx = dgvUltimas.Rows.Add();
                var row = dgvUltimas.Rows[idx];
                row.Cells["colFecha"].Value = m.Fecha.ToString("dd/MM/yyyy");
                row.Cells["colNombre"].Value = m.Nombre;
                row.Cells["colTipoMov"].Value = m.Tipo;
                row.Cells["colCuentaMov"].Value = m.Cuenta ?? "";
                string signo = m.EsIngreso ? "+" : "-";
                row.Cells["colMonto"].Value = $"{signo} RD$ {m.Monto:N2}";
            }
            dgvUltimas.ClearSelection();
        }
    }
}