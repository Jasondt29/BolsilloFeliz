using static System.Net.Mime.MediaTypeNames;
#nullable enable
using Font = System.Drawing.Font;
namespace WinFormsClient.Forms
{
    partial class FrmTransferencias
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmTransferencias));
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            pnlMenu = new Panel();
            btnEntidades = new Button();
            btnPrestamos = new Button();
            btnDeudas = new Button();
            btnAhorros = new Button();
            btnPresupuestos = new Button();
            btnCategorias = new Button();
            btnTransferencias = new Button();
            btnTransacciones = new Button();
            btnCuentas = new Button();
            btnInicio = new Button();
            picLogo = new PictureBox();
            pnlContenido = new Panel();
            dgvTransferencias = new DataGridView();
            colEditar = new DataGridViewButtonColumn();
            colEliminar = new DataGridViewButtonColumn();
            pnlFormulario = new Panel();
            lblNuevaTransferencia = new Label();
            lblCuentaOrigen = new Label();
            cmbCuentaOrigen = new ComboBox();
            lblCuentaDestino = new Label();
            cmbCuentaDestino = new ComboBox();
            lblMonto = new Label();
            txtMonto = new TextBox();
            lblFecha = new Label();
            dtpFecha = new DateTimePicker();
            lblEstado = new Label();
            cmbEstado = new ComboBox();
            lblDescripcion = new Label();
            txtDescripcion = new TextBox();
            btnAgregar = new Button();
            btnLimpiar = new Button();
            pnlSuperior = new Panel();
            lblTitulo = new Label();
            lblUsuario = new Label();
            btnCerrarSesion = new Button();
            pnlMenu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            pnlContenido.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTransferencias).BeginInit();
            pnlFormulario.SuspendLayout();
            pnlSuperior.SuspendLayout();
            SuspendLayout();
            // 
            // pnlMenu
            // 
            pnlMenu.AutoScroll = true;
            pnlMenu.BackColor = Color.FromArgb(8, 69, 42);
            pnlMenu.Controls.Add(btnEntidades);
            pnlMenu.Controls.Add(btnPrestamos);
            pnlMenu.Controls.Add(btnDeudas);
            pnlMenu.Controls.Add(btnAhorros);
            pnlMenu.Controls.Add(btnPresupuestos);
            pnlMenu.Controls.Add(btnCategorias);
            pnlMenu.Controls.Add(btnTransferencias);
            pnlMenu.Controls.Add(btnTransacciones);
            pnlMenu.Controls.Add(btnCuentas);
            pnlMenu.Controls.Add(btnInicio);
            pnlMenu.Controls.Add(picLogo);
            pnlMenu.Dock = DockStyle.Left;
            pnlMenu.Location = new Point(0, 0);
            pnlMenu.Name = "pnlMenu";
            pnlMenu.Size = new Size(200, 620);
            pnlMenu.TabIndex = 0;
            // 
            // btnEntidades
            // 
            btnEntidades.Cursor = Cursors.Hand;
            btnEntidades.FlatAppearance.BorderSize = 0;
            btnEntidades.FlatStyle = FlatStyle.Flat;
            btnEntidades.Font = new Font("Segoe UI", 10F);
            btnEntidades.ForeColor = Color.White;
            btnEntidades.Location = new Point(10, 465);
            btnEntidades.Name = "btnEntidades";
            btnEntidades.Padding = new Padding(10, 0, 0, 0);
            btnEntidades.Size = new Size(180, 36);
            btnEntidades.TabIndex = 10;
            btnEntidades.Text = "Entidades";
            btnEntidades.TextAlign = ContentAlignment.MiddleLeft;
            btnEntidades.UseVisualStyleBackColor = false;
            // 
            // btnPrestamos
            // 
            btnPrestamos.Cursor = Cursors.Hand;
            btnPrestamos.FlatAppearance.BorderSize = 0;
            btnPrestamos.FlatStyle = FlatStyle.Flat;
            btnPrestamos.Font = new Font("Segoe UI", 10F);
            btnPrestamos.ForeColor = Color.White;
            btnPrestamos.Location = new Point(10, 425);
            btnPrestamos.Name = "btnPrestamos";
            btnPrestamos.Padding = new Padding(10, 0, 0, 0);
            btnPrestamos.Size = new Size(180, 36);
            btnPrestamos.TabIndex = 9;
            btnPrestamos.Text = "Préstamos";
            btnPrestamos.TextAlign = ContentAlignment.MiddleLeft;
            btnPrestamos.UseVisualStyleBackColor = false;
            // 
            // btnDeudas
            // 
            btnDeudas.Cursor = Cursors.Hand;
            btnDeudas.FlatAppearance.BorderSize = 0;
            btnDeudas.FlatStyle = FlatStyle.Flat;
            btnDeudas.Font = new Font("Segoe UI", 10F);
            btnDeudas.ForeColor = Color.White;
            btnDeudas.Location = new Point(10, 385);
            btnDeudas.Name = "btnDeudas";
            btnDeudas.Padding = new Padding(10, 0, 0, 0);
            btnDeudas.Size = new Size(180, 36);
            btnDeudas.TabIndex = 8;
            btnDeudas.Text = "Deudas";
            btnDeudas.TextAlign = ContentAlignment.MiddleLeft;
            btnDeudas.UseVisualStyleBackColor = false;
            // 
            // btnAhorros
            // 
            btnAhorros.Cursor = Cursors.Hand;
            btnAhorros.FlatAppearance.BorderSize = 0;
            btnAhorros.FlatStyle = FlatStyle.Flat;
            btnAhorros.Font = new Font("Segoe UI", 10F);
            btnAhorros.ForeColor = Color.White;
            btnAhorros.Location = new Point(10, 345);
            btnAhorros.Name = "btnAhorros";
            btnAhorros.Padding = new Padding(10, 0, 0, 0);
            btnAhorros.Size = new Size(180, 36);
            btnAhorros.TabIndex = 7;
            btnAhorros.Text = "Ahorros";
            btnAhorros.TextAlign = ContentAlignment.MiddleLeft;
            btnAhorros.UseVisualStyleBackColor = false;
            // 
            // btnPresupuestos
            // 
            btnPresupuestos.Cursor = Cursors.Hand;
            btnPresupuestos.FlatAppearance.BorderSize = 0;
            btnPresupuestos.FlatStyle = FlatStyle.Flat;
            btnPresupuestos.Font = new Font("Segoe UI", 10F);
            btnPresupuestos.ForeColor = Color.White;
            btnPresupuestos.Location = new Point(10, 305);
            btnPresupuestos.Name = "btnPresupuestos";
            btnPresupuestos.Padding = new Padding(10, 0, 0, 0);
            btnPresupuestos.Size = new Size(180, 36);
            btnPresupuestos.TabIndex = 6;
            btnPresupuestos.Text = "Presupuestos";
            btnPresupuestos.TextAlign = ContentAlignment.MiddleLeft;
            btnPresupuestos.UseVisualStyleBackColor = false;
            // 
            // btnCategorias
            // 
            btnCategorias.Cursor = Cursors.Hand;
            btnCategorias.FlatAppearance.BorderSize = 0;
            btnCategorias.FlatStyle = FlatStyle.Flat;
            btnCategorias.Font = new Font("Segoe UI", 10F);
            btnCategorias.ForeColor = Color.White;
            btnCategorias.Location = new Point(10, 265);
            btnCategorias.Name = "btnCategorias";
            btnCategorias.Padding = new Padding(10, 0, 0, 0);
            btnCategorias.Size = new Size(180, 36);
            btnCategorias.TabIndex = 5;
            btnCategorias.Text = "Categorias";
            btnCategorias.TextAlign = ContentAlignment.MiddleLeft;
            btnCategorias.UseVisualStyleBackColor = false;
            // 
            // btnTransferencias
            // 
            btnTransferencias.BackColor = Color.FromArgb(0, 136, 63);
            btnTransferencias.Cursor = Cursors.Hand;
            btnTransferencias.FlatAppearance.BorderSize = 0;
            btnTransferencias.FlatStyle = FlatStyle.Flat;
            btnTransferencias.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnTransferencias.ForeColor = Color.White;
            btnTransferencias.Location = new Point(10, 225);
            btnTransferencias.Name = "btnTransferencias";
            btnTransferencias.Padding = new Padding(10, 0, 0, 0);
            btnTransferencias.Size = new Size(180, 36);
            btnTransferencias.TabIndex = 4;
            btnTransferencias.Text = "Transferencias";
            btnTransferencias.TextAlign = ContentAlignment.MiddleLeft;
            btnTransferencias.UseVisualStyleBackColor = false;
            // 
            // btnTransacciones
            // 
            btnTransacciones.Cursor = Cursors.Hand;
            btnTransacciones.FlatAppearance.BorderSize = 0;
            btnTransacciones.FlatStyle = FlatStyle.Flat;
            btnTransacciones.Font = new Font("Segoe UI", 10F);
            btnTransacciones.ForeColor = Color.White;
            btnTransacciones.Location = new Point(10, 185);
            btnTransacciones.Name = "btnTransacciones";
            btnTransacciones.Padding = new Padding(10, 0, 0, 0);
            btnTransacciones.Size = new Size(180, 36);
            btnTransacciones.TabIndex = 3;
            btnTransacciones.Text = "Transacciones";
            btnTransacciones.TextAlign = ContentAlignment.MiddleLeft;
            btnTransacciones.UseVisualStyleBackColor = false;
            // 
            // btnCuentas
            // 
            btnCuentas.Cursor = Cursors.Hand;
            btnCuentas.FlatAppearance.BorderSize = 0;
            btnCuentas.FlatStyle = FlatStyle.Flat;
            btnCuentas.Font = new Font("Segoe UI", 10F);
            btnCuentas.ForeColor = Color.White;
            btnCuentas.Location = new Point(10, 145);
            btnCuentas.Name = "btnCuentas";
            btnCuentas.Padding = new Padding(10, 0, 0, 0);
            btnCuentas.Size = new Size(180, 36);
            btnCuentas.TabIndex = 2;
            btnCuentas.Text = "Cuentas";
            btnCuentas.TextAlign = ContentAlignment.MiddleLeft;
            btnCuentas.UseVisualStyleBackColor = false;
            // 
            // btnInicio
            // 
            btnInicio.Cursor = Cursors.Hand;
            btnInicio.FlatAppearance.BorderSize = 0;
            btnInicio.FlatStyle = FlatStyle.Flat;
            btnInicio.Font = new Font("Segoe UI", 10F);
            btnInicio.ForeColor = Color.White;
            btnInicio.Location = new Point(10, 105);
            btnInicio.Name = "btnInicio";
            btnInicio.Padding = new Padding(10, 0, 0, 0);
            btnInicio.Size = new Size(180, 36);
            btnInicio.TabIndex = 1;
            btnInicio.Text = "Inicio";
            btnInicio.TextAlign = ContentAlignment.MiddleLeft;
            btnInicio.UseVisualStyleBackColor = false;
            // 
            // picLogo
            // 
            picLogo.BackColor = Color.Transparent;
            picLogo.Image = (System.Drawing.Image)resources.GetObject("picLogo.Image");
            picLogo.Location = new Point(15, 12);
            picLogo.Name = "picLogo";
            picLogo.Size = new Size(170, 85);
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picLogo.TabIndex = 0;
            picLogo.TabStop = false;
            // 
            // pnlContenido
            // 
            pnlContenido.BackColor = Color.FromArgb(226, 245, 235);
            pnlContenido.Controls.Add(dgvTransferencias);
            pnlContenido.Controls.Add(pnlFormulario);
            pnlContenido.Controls.Add(pnlSuperior);
            pnlContenido.Dock = DockStyle.Fill;
            pnlContenido.Location = new Point(200, 0);
            pnlContenido.Name = "pnlContenido";
            pnlContenido.Size = new Size(1104, 620);
            pnlContenido.TabIndex = 1;
            // 
            // dgvTransferencias
            // 
            dgvTransferencias.AllowUserToAddRows = false;
            dgvTransferencias.AllowUserToDeleteRows = false;
            dgvTransferencias.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvTransferencias.BackgroundColor = Color.White;
            dgvTransferencias.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(240, 244, 242);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(8, 22, 63);
            dgvTransferencias.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvTransferencias.ColumnHeadersHeight = 38;
            dgvTransferencias.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvTransferencias.Columns.AddRange(new DataGridViewColumn[] { colEditar, colEliminar });
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = SystemColors.Window;
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 9.5F);
            dataGridViewCellStyle4.ForeColor = Color.FromArgb(8, 22, 63);
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(215, 240, 225);
            dataGridViewCellStyle4.SelectionForeColor = Color.FromArgb(8, 22, 63);
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.False;
            dgvTransferencias.DefaultCellStyle = dataGridViewCellStyle4;
            dgvTransferencias.EnableHeadersVisualStyles = false;
            dgvTransferencias.GridColor = Color.FromArgb(215, 225, 220);
            dgvTransferencias.Location = new Point(20, 310);
            dgvTransferencias.MultiSelect = false;
            dgvTransferencias.Name = "dgvTransferencias";
            dgvTransferencias.ReadOnly = true;
            dgvTransferencias.RowHeadersVisible = false;
            dgvTransferencias.RowTemplate.Height = 38;
            dgvTransferencias.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTransferencias.Size = new Size(1064, 290);
            dgvTransferencias.TabIndex = 2;
            // 
            // colEditar
            // 
            colEditar.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(13, 71, 161);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(13, 71, 161);
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            colEditar.DefaultCellStyle = dataGridViewCellStyle2;
            colEditar.FlatStyle = FlatStyle.Flat;
            colEditar.HeaderText = "";
            colEditar.Name = "colEditar";
            colEditar.ReadOnly = true;
            colEditar.Resizable = DataGridViewTriState.False;
            colEditar.Text = "Editar";
            colEditar.UseColumnTextForButtonValue = true;
            colEditar.Width = 80;
            // 
            // colEliminar
            // 
            colEliminar.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(211, 47, 47);
            dataGridViewCellStyle3.ForeColor = Color.White;
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(211, 47, 47);
            dataGridViewCellStyle3.SelectionForeColor = Color.White;
            colEliminar.DefaultCellStyle = dataGridViewCellStyle3;
            colEliminar.FlatStyle = FlatStyle.Flat;
            colEliminar.HeaderText = "";
            colEliminar.Name = "colEliminar";
            colEliminar.ReadOnly = true;
            colEliminar.Resizable = DataGridViewTriState.False;
            colEliminar.Text = "Eliminar";
            colEliminar.UseColumnTextForButtonValue = true;
            colEliminar.Width = 90;
            // 
            // pnlFormulario
            // 
            pnlFormulario.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlFormulario.BackColor = Color.FromArgb(226, 245, 235);
            pnlFormulario.Controls.Add(lblNuevaTransferencia);
            pnlFormulario.Controls.Add(lblCuentaOrigen);
            pnlFormulario.Controls.Add(cmbCuentaOrigen);
            pnlFormulario.Controls.Add(lblCuentaDestino);
            pnlFormulario.Controls.Add(cmbCuentaDestino);
            pnlFormulario.Controls.Add(lblMonto);
            pnlFormulario.Controls.Add(txtMonto);
            pnlFormulario.Controls.Add(lblFecha);
            pnlFormulario.Controls.Add(dtpFecha);
            pnlFormulario.Controls.Add(lblEstado);
            pnlFormulario.Controls.Add(cmbEstado);
            pnlFormulario.Controls.Add(lblDescripcion);
            pnlFormulario.Controls.Add(txtDescripcion);
            pnlFormulario.Controls.Add(btnAgregar);
            pnlFormulario.Controls.Add(btnLimpiar);
            pnlFormulario.Location = new Point(20, 62);
            pnlFormulario.Name = "pnlFormulario";
            pnlFormulario.Size = new Size(1064, 240);
            pnlFormulario.TabIndex = 1;
            // 
            // lblNuevaTransferencia
            // 
            lblNuevaTransferencia.AutoSize = true;
            lblNuevaTransferencia.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
            lblNuevaTransferencia.ForeColor = Color.FromArgb(8, 22, 63);
            lblNuevaTransferencia.Location = new Point(15, 5);
            lblNuevaTransferencia.Name = "lblNuevaTransferencia";
            lblNuevaTransferencia.Size = new Size(169, 23);
            lblNuevaTransferencia.TabIndex = 0;
            lblNuevaTransferencia.Text = "Nueva transferencia";
            // 
            // lblCuentaOrigen
            // 
            lblCuentaOrigen.AutoSize = true;
            lblCuentaOrigen.Font = new Font("Segoe UI", 10F);
            lblCuentaOrigen.Location = new Point(15, 42);
            lblCuentaOrigen.Name = "lblCuentaOrigen";
            lblCuentaOrigen.Size = new Size(99, 19);
            lblCuentaOrigen.TabIndex = 1;
            lblCuentaOrigen.Text = "Cuenta origen:";
            // 
            // cmbCuentaOrigen
            // 
            cmbCuentaOrigen.BackColor = Color.White;
            cmbCuentaOrigen.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCuentaOrigen.Font = new Font("Segoe UI", 11F);
            cmbCuentaOrigen.Location = new Point(150, 37);
            cmbCuentaOrigen.Name = "cmbCuentaOrigen";
            cmbCuentaOrigen.Size = new Size(350, 28);
            cmbCuentaOrigen.TabIndex = 1;
            // 
            // lblCuentaDestino
            // 
            lblCuentaDestino.AutoSize = true;
            lblCuentaDestino.Font = new Font("Segoe UI", 10F);
            lblCuentaDestino.Location = new Point(550, 42);
            lblCuentaDestino.Name = "lblCuentaDestino";
            lblCuentaDestino.Size = new Size(105, 19);
            lblCuentaDestino.TabIndex = 2;
            lblCuentaDestino.Text = "Cuenta destino:";
            // 
            // cmbCuentaDestino
            // 
            cmbCuentaDestino.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cmbCuentaDestino.BackColor = Color.White;
            cmbCuentaDestino.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCuentaDestino.Font = new Font("Segoe UI", 11F);
            cmbCuentaDestino.Location = new Point(670, 37);
            cmbCuentaDestino.Name = "cmbCuentaDestino";
            cmbCuentaDestino.Size = new Size(375, 28);
            cmbCuentaDestino.TabIndex = 2;
            // 
            // lblMonto
            // 
            lblMonto.AutoSize = true;
            lblMonto.Font = new Font("Segoe UI", 10F);
            lblMonto.Location = new Point(15, 80);
            lblMonto.Name = "lblMonto";
            lblMonto.Size = new Size(54, 19);
            lblMonto.TabIndex = 3;
            lblMonto.Text = "Monto:";
            // 
            // txtMonto
            // 
            txtMonto.BackColor = Color.White;
            txtMonto.Font = new Font("Segoe UI", 11F);
            txtMonto.Location = new Point(150, 75);
            txtMonto.Name = "txtMonto";
            txtMonto.PlaceholderText = "0.00";
            txtMonto.Size = new Size(350, 27);
            txtMonto.TabIndex = 3;
            // 
            // lblFecha
            // 
            lblFecha.AutoSize = true;
            lblFecha.Font = new Font("Segoe UI", 10F);
            lblFecha.Location = new Point(550, 80);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(47, 19);
            lblFecha.TabIndex = 4;
            lblFecha.Text = "Fecha:";
            // 
            // dtpFecha
            // 
            dtpFecha.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dtpFecha.Font = new Font("Segoe UI", 11F);
            dtpFecha.Format = DateTimePickerFormat.Short;
            dtpFecha.Location = new Point(670, 75);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(375, 27);
            dtpFecha.TabIndex = 4;
            // 
            // lblEstado
            // 
            lblEstado.AutoSize = true;
            lblEstado.Font = new Font("Segoe UI", 10F);
            lblEstado.Location = new Point(15, 118);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(53, 19);
            lblEstado.TabIndex = 5;
            lblEstado.Text = "Estado:";
            // 
            // cmbEstado
            // 
            cmbEstado.BackColor = Color.White;
            cmbEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEstado.Font = new Font("Segoe UI", 11F);
            cmbEstado.Items.AddRange(new object[] { "Completada", "Pendiente", "Anulada" });
            cmbEstado.Location = new Point(150, 113);
            cmbEstado.Name = "cmbEstado";
            cmbEstado.Size = new Size(350, 28);
            cmbEstado.TabIndex = 5;
            // 
            // lblDescripcion
            // 
            lblDescripcion.AutoSize = true;
            lblDescripcion.Font = new Font("Segoe UI", 10F);
            lblDescripcion.Location = new Point(550, 118);
            lblDescripcion.Name = "lblDescripcion";
            lblDescripcion.Size = new Size(82, 19);
            lblDescripcion.TabIndex = 6;
            lblDescripcion.Text = "Descripción:";
            // 
            // txtDescripcion
            // 
            txtDescripcion.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtDescripcion.BackColor = Color.White;
            txtDescripcion.Font = new Font("Segoe UI", 11F);
            txtDescripcion.Location = new Point(670, 113);
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.PlaceholderText = "Ej: Traslado a ahorros";
            txtDescripcion.Size = new Size(375, 27);
            txtDescripcion.TabIndex = 6;
            // 
            // btnAgregar
            // 
            btnAgregar.BackColor = Color.FromArgb(0, 107, 40);
            btnAgregar.Cursor = Cursors.Hand;
            btnAgregar.FlatAppearance.BorderSize = 0;
            btnAgregar.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 130, 50);
            btnAgregar.FlatStyle = FlatStyle.Flat;
            btnAgregar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnAgregar.ForeColor = Color.White;
            btnAgregar.Location = new Point(355, 175);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(215, 36);
            btnAgregar.TabIndex = 7;
            btnAgregar.Text = "+   Agregar transferencia";
            btnAgregar.UseVisualStyleBackColor = false;
            // 
            // btnLimpiar
            // 
            btnLimpiar.BackColor = Color.White;
            btnLimpiar.Cursor = Cursors.Hand;
            btnLimpiar.FlatAppearance.MouseOverBackColor = Color.FromArgb(235, 242, 238);
            btnLimpiar.FlatStyle = FlatStyle.Flat;
            btnLimpiar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnLimpiar.ForeColor = Color.FromArgb(8, 22, 63);
            btnLimpiar.Location = new Point(585, 175);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(125, 36);
            btnLimpiar.TabIndex = 8;
            btnLimpiar.Text = "↻   Limpiar";
            btnLimpiar.UseVisualStyleBackColor = false;
            // 
            // pnlSuperior
            // 
            pnlSuperior.BackColor = Color.FromArgb(8, 69, 42);
            pnlSuperior.Controls.Add(lblTitulo);
            pnlSuperior.Controls.Add(lblUsuario);
            pnlSuperior.Controls.Add(btnCerrarSesion);
            pnlSuperior.Dock = DockStyle.Top;
            pnlSuperior.Location = new Point(0, 0);
            pnlSuperior.Name = "pnlSuperior";
            pnlSuperior.Size = new Size(1104, 52);
            pnlSuperior.TabIndex = 0;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(20, 12);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(148, 28);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Transferencias";
            // 
            // lblUsuario
            // 
            lblUsuario.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblUsuario.Font = new Font("Segoe UI", 10.5F);
            lblUsuario.ForeColor = Color.White;
            lblUsuario.Location = new Point(660, 15);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(280, 22);
            lblUsuario.TabIndex = 1;
            lblUsuario.Text = "Hola, Usuario";
            lblUsuario.TextAlign = ContentAlignment.MiddleRight;
            // 
            // btnCerrarSesion
            // 
            btnCerrarSesion.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCerrarSesion.BackColor = Color.FromArgb(200, 35, 51);
            btnCerrarSesion.Cursor = Cursors.Hand;
            btnCerrarSesion.FlatAppearance.BorderSize = 0;
            btnCerrarSesion.FlatStyle = FlatStyle.Flat;
            btnCerrarSesion.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnCerrarSesion.ForeColor = Color.White;
            btnCerrarSesion.Location = new Point(955, 10);
            btnCerrarSesion.Name = "btnCerrarSesion";
            btnCerrarSesion.Size = new Size(125, 32);
            btnCerrarSesion.TabIndex = 2;
            btnCerrarSesion.Text = "Cerrar sesión";
            btnCerrarSesion.UseVisualStyleBackColor = false;
            // 
            // FrmTransferencias
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(226, 245, 235);
            ClientSize = new Size(1304, 620);
            Controls.Add(pnlContenido);
            Controls.Add(pnlMenu);
            Font = new Font("Segoe UI", 9F);
            ForeColor = Color.FromArgb(8, 22, 63);
            MinimumSize = new Size(1320, 620);
            Name = "FrmTransferencias";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "BolsilloFeliz - Transferencias";
            pnlMenu.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            pnlContenido.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvTransferencias).EndInit();
            pnlFormulario.ResumeLayout(false);
            pnlFormulario.PerformLayout();
            pnlSuperior.ResumeLayout(false);
            pnlSuperior.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlMenu;
        private PictureBox picLogo;
        private Button btnInicio;
        private Button btnCuentas;
        private Button btnTransacciones;
        private Button btnTransferencias;
        private Button btnCategorias;
        private Button btnPresupuestos;
        private Button btnAhorros;
        private Button btnDeudas;
        private Button btnPrestamos;
        private Button btnEntidades;

        private Panel pnlContenido;
        private Panel pnlSuperior;
        private Label lblTitulo;
        private Label lblUsuario;
        private Button btnCerrarSesion;

        private Panel pnlFormulario;
        private Label lblNuevaTransferencia;
        private Label lblCuentaOrigen;
        private ComboBox cmbCuentaOrigen;
        private Label lblCuentaDestino;
        private ComboBox cmbCuentaDestino;
        private Label lblMonto;
        private TextBox txtMonto;
        private Label lblFecha;
        private DateTimePicker dtpFecha;
        private Label lblEstado;
        private ComboBox cmbEstado;
        private Label lblDescripcion;
        private TextBox txtDescripcion;
        private Button btnAgregar;
        private Button btnLimpiar;

        private DataGridView dgvTransferencias;
        private DataGridViewButtonColumn colEditar;
        private DataGridViewButtonColumn colEliminar;
    }
}