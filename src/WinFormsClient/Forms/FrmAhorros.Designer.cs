namespace WinFormsClient.Forms
{
    partial class FrmAhorros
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
            DataGridViewCellStyle headerStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle rowStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle editBtnStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle deleteBtnStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle editAporteBtnStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle deleteAporteBtnStyle = new DataGridViewCellStyle();

            pnlMenu = new Panel();
            picLogo = new PictureBox();
            btnDashboard = new Button();
            btnCuentas = new Button();
            btnTransacciones = new Button();
            btnTransferencias = new Button();
            btnCategorias = new Button();
            btnPresupuestos = new Button();
            btnAhorros = new Button();
            btnDeudas = new Button();
            btnPrestamos = new Button();
            btnEntidades = new Button();
            btnMonedas = new Button();

            pnlContenido = new Panel();
            pnlSuperior = new Panel();
            lblTitulo = new Label();
            lblUsuario = new Label();
            btnCerrarSesion = new Button();

            pnlFormulario = new Panel();
            lblNuevoAhorro = new Label();
            lblNombre = new Label();
            txtNombre = new TextBox();
            lblMoneda = new Label();
            cmbMoneda = new ComboBox();
            lblObjetivo = new Label();
            txtMontoObjetivo = new TextBox();
            lblAhorrado = new Label();
            txtAhorrado = new TextBox();
            lblFechaObjetivo = new Label();
            dtpFechaObjetivo = new DateTimePicker();
            lblEstado = new Label();
            cmbEstado = new ComboBox();
            lblDescripcion = new Label();
            txtDescripcion = new TextBox();
            btnAgregar = new Button();
            btnLimpiar = new Button();

            dgvMetas = new DataGridView();
            colEditar = new DataGridViewButtonColumn();
            colEliminar = new DataGridViewButtonColumn();

            lblAportesTitulo = new Label();
            btnRegistrarAporte = new Button();
            dgvAportes = new DataGridView();
            colEditarAporte = new DataGridViewButtonColumn();
            colEliminarAporte = new DataGridViewButtonColumn();

            pnlMenu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            pnlContenido.SuspendLayout();
            pnlSuperior.SuspendLayout();
            pnlFormulario.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMetas).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvAportes).BeginInit();
            SuspendLayout();

            // 
            // pnlMenu
            // 
            pnlMenu.BackColor = Color.FromArgb(8, 69, 42);
            pnlMenu.Controls.Add(picLogo);
            pnlMenu.Controls.Add(btnDashboard);
            pnlMenu.Controls.Add(btnCuentas);
            pnlMenu.Controls.Add(btnTransacciones);
            pnlMenu.Controls.Add(btnTransferencias);
            pnlMenu.Controls.Add(btnCategorias);
            pnlMenu.Controls.Add(btnPresupuestos);
            pnlMenu.Controls.Add(btnAhorros);
            pnlMenu.Controls.Add(btnDeudas);
            pnlMenu.Controls.Add(btnPrestamos);
            pnlMenu.Controls.Add(btnEntidades);
            pnlMenu.Controls.Add(btnMonedas);
            pnlMenu.Dock = DockStyle.Left;
            pnlMenu.Location = new Point(0, 0);
            pnlMenu.Name = "pnlMenu";
            pnlMenu.Size = new Size(200, 680);
            pnlMenu.TabIndex = 0;

            picLogo.BackColor = Color.Transparent;
            picLogo.Image = Properties.Resources.Logo;
            picLogo.Location = new Point(15, 12);
            picLogo.Name = "picLogo";
            picLogo.Size = new Size(170, 88);
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picLogo.TabIndex = 0;
            picLogo.TabStop = false;

            btnDashboard.BackColor = Color.FromArgb(8, 69, 42);
            btnDashboard.Cursor = Cursors.Hand;
            btnDashboard.FlatAppearance.BorderSize = 0;
            btnDashboard.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 107, 40);
            btnDashboard.FlatStyle = FlatStyle.Flat;
            btnDashboard.Font = new Font("Segoe UI", 10F);
            btnDashboard.ForeColor = Color.White;
            btnDashboard.Location = new Point(10, 105);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Padding = new Padding(10, 0, 0, 0);
            btnDashboard.Size = new Size(180, 36);
            btnDashboard.TabIndex = 1;
            btnDashboard.Text = "Inicio";
            btnDashboard.TextAlign = ContentAlignment.MiddleLeft;
            btnDashboard.UseVisualStyleBackColor = false;

            btnCuentas.BackColor = Color.FromArgb(8, 69, 42);
            btnCuentas.Cursor = Cursors.Hand;
            btnCuentas.FlatAppearance.BorderSize = 0;
            btnCuentas.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 107, 40);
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

            btnTransacciones.BackColor = Color.FromArgb(8, 69, 42);
            btnTransacciones.Cursor = Cursors.Hand;
            btnTransacciones.FlatAppearance.BorderSize = 0;
            btnTransacciones.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 107, 40);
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

            btnTransferencias.BackColor = Color.FromArgb(8, 69, 42);
            btnTransferencias.Cursor = Cursors.Hand;
            btnTransferencias.FlatAppearance.BorderSize = 0;
            btnTransferencias.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 107, 40);
            btnTransferencias.FlatStyle = FlatStyle.Flat;
            btnTransferencias.Font = new Font("Segoe UI", 10F);
            btnTransferencias.ForeColor = Color.White;
            btnTransferencias.Location = new Point(10, 225);
            btnTransferencias.Name = "btnTransferencias";
            btnTransferencias.Padding = new Padding(10, 0, 0, 0);
            btnTransferencias.Size = new Size(180, 36);
            btnTransferencias.TabIndex = 4;
            btnTransferencias.Text = "Transferencias";
            btnTransferencias.TextAlign = ContentAlignment.MiddleLeft;
            btnTransferencias.UseVisualStyleBackColor = false;

            btnCategorias.BackColor = Color.FromArgb(8, 69, 42);
            btnCategorias.Cursor = Cursors.Hand;
            btnCategorias.FlatAppearance.BorderSize = 0;
            btnCategorias.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 107, 40);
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

            btnPresupuestos.BackColor = Color.FromArgb(8, 69, 42);
            btnPresupuestos.Cursor = Cursors.Hand;
            btnPresupuestos.FlatAppearance.BorderSize = 0;
            btnPresupuestos.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 107, 40);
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

            btnAhorros.BackColor = Color.FromArgb(0, 136, 63);
            btnAhorros.Cursor = Cursors.Hand;
            btnAhorros.FlatAppearance.BorderSize = 0;
            btnAhorros.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 150, 65);
            btnAhorros.FlatStyle = FlatStyle.Flat;
            btnAhorros.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAhorros.ForeColor = Color.White;
            btnAhorros.Location = new Point(10, 345);
            btnAhorros.Name = "btnAhorros";
            btnAhorros.Padding = new Padding(10, 0, 0, 0);
            btnAhorros.Size = new Size(180, 36);
            btnAhorros.TabIndex = 7;
            btnAhorros.Text = "Ahorros";
            btnAhorros.TextAlign = ContentAlignment.MiddleLeft;
            btnAhorros.UseVisualStyleBackColor = false;

            btnDeudas.BackColor = Color.FromArgb(8, 69, 42);
            btnDeudas.Cursor = Cursors.Hand;
            btnDeudas.FlatAppearance.BorderSize = 0;
            btnDeudas.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 107, 40);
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

            btnPrestamos.BackColor = Color.FromArgb(8, 69, 42);
            btnPrestamos.Cursor = Cursors.Hand;
            btnPrestamos.FlatAppearance.BorderSize = 0;
            btnPrestamos.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 107, 40);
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

            btnEntidades.BackColor = Color.FromArgb(8, 69, 42);
            btnEntidades.Cursor = Cursors.Hand;
            btnEntidades.FlatAppearance.BorderSize = 0;
            btnEntidades.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 107, 40);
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

            btnMonedas.BackColor = Color.FromArgb(8, 69, 42);
            btnMonedas.Cursor = Cursors.Hand;
            btnMonedas.FlatAppearance.BorderSize = 0;
            btnMonedas.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 107, 40);
            btnMonedas.FlatStyle = FlatStyle.Flat;
            btnMonedas.Font = new Font("Segoe UI", 10F);
            btnMonedas.ForeColor = Color.White;
            btnMonedas.Location = new Point(10, 505);
            btnMonedas.Name = "btnMonedas";
            btnMonedas.Padding = new Padding(10, 0, 0, 0);
            btnMonedas.Size = new Size(180, 36);
            btnMonedas.TabIndex = 11;
            btnMonedas.Text = "Monedas";
            btnMonedas.TextAlign = ContentAlignment.MiddleLeft;
            btnMonedas.UseVisualStyleBackColor = false;

            // 
            // pnlContenido
            // 
            pnlContenido.BackColor = Color.FromArgb(226, 245, 235);
            pnlContenido.Controls.Add(dgvAportes);
            pnlContenido.Controls.Add(btnRegistrarAporte);
            pnlContenido.Controls.Add(lblAportesTitulo);
            pnlContenido.Controls.Add(dgvMetas);
            pnlContenido.Controls.Add(pnlFormulario);
            pnlContenido.Controls.Add(pnlSuperior);
            pnlContenido.Dock = DockStyle.Fill;
            pnlContenido.Location = new Point(200, 0);
            pnlContenido.Name = "pnlContenido";
            pnlContenido.Size = new Size(1104, 680);
            pnlContenido.TabIndex = 1;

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

            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(20, 12);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(88, 28);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Ahorros";

            lblUsuario.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblUsuario.Font = new Font("Segoe UI", 10.5F);
            lblUsuario.ForeColor = Color.White;
            lblUsuario.Location = new Point(660, 15);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(280, 22);
            lblUsuario.TabIndex = 1;
            lblUsuario.Text = "Hola, Usuario";
            lblUsuario.TextAlign = ContentAlignment.MiddleRight;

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
            // pnlFormulario
            // 
            pnlFormulario.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlFormulario.BackColor = Color.FromArgb(226, 245, 235);
            pnlFormulario.Controls.Add(lblNuevoAhorro);
            pnlFormulario.Controls.Add(lblNombre);
            pnlFormulario.Controls.Add(txtNombre);
            pnlFormulario.Controls.Add(lblMoneda);
            pnlFormulario.Controls.Add(cmbMoneda);
            pnlFormulario.Controls.Add(lblObjetivo);
            pnlFormulario.Controls.Add(txtMontoObjetivo);
            pnlFormulario.Controls.Add(lblAhorrado);
            pnlFormulario.Controls.Add(txtAhorrado);
            pnlFormulario.Controls.Add(lblFechaObjetivo);
            pnlFormulario.Controls.Add(dtpFechaObjetivo);
            pnlFormulario.Controls.Add(lblEstado);
            pnlFormulario.Controls.Add(cmbEstado);
            pnlFormulario.Controls.Add(lblDescripcion);
            pnlFormulario.Controls.Add(txtDescripcion);
            pnlFormulario.Controls.Add(btnAgregar);
            pnlFormulario.Controls.Add(btnLimpiar);
            pnlFormulario.Location = new Point(20, 60);
            pnlFormulario.Name = "pnlFormulario";
            pnlFormulario.Size = new Size(1064, 240);
            pnlFormulario.TabIndex = 1;

            lblNuevoAhorro.AutoSize = true;
            lblNuevoAhorro.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
            lblNuevoAhorro.ForeColor = Color.FromArgb(8, 22, 63);
            lblNuevoAhorro.Location = new Point(15, 4);
            lblNuevoAhorro.Name = "lblNuevoAhorro";
            lblNuevoAhorro.Size = new Size(122, 23);
            lblNuevoAhorro.TabIndex = 0;
            lblNuevoAhorro.Text = "Nuevo ahorro";

            lblNombre.AutoSize = true;
            lblNombre.Font = new Font("Segoe UI", 10F);
            lblNombre.Location = new Point(15, 40);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(60, 19);
            lblNombre.TabIndex = 1;
            lblNombre.Text = "Nombre:";

            txtNombre.BackColor = Color.White;
            txtNombre.Font = new Font("Segoe UI", 11F);
            txtNombre.Location = new Point(150, 35);
            txtNombre.Name = "txtNombre";
            txtNombre.PlaceholderText = "Ej: Fondo de emergencia";
            txtNombre.Size = new Size(350, 27);
            txtNombre.TabIndex = 2;

            lblMoneda.AutoSize = true;
            lblMoneda.Font = new Font("Segoe UI", 10F);
            lblMoneda.Location = new Point(550, 40);
            lblMoneda.Name = "lblMoneda";
            lblMoneda.Size = new Size(63, 19);
            lblMoneda.TabIndex = 3;
            lblMoneda.Text = "Moneda:";

            cmbMoneda.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cmbMoneda.BackColor = Color.White;
            cmbMoneda.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMoneda.Font = new Font("Segoe UI", 11F);
            cmbMoneda.FormattingEnabled = true;
            cmbMoneda.Location = new Point(670, 35);
            cmbMoneda.Name = "cmbMoneda";
            cmbMoneda.Size = new Size(375, 28);
            cmbMoneda.TabIndex = 4;

            lblObjetivo.AutoSize = true;
            lblObjetivo.Font = new Font("Segoe UI", 10F);
            lblObjetivo.Location = new Point(15, 76);
            lblObjetivo.Name = "lblObjetivo";
            lblObjetivo.Size = new Size(63, 19);
            lblObjetivo.TabIndex = 5;
            lblObjetivo.Text = "Objetivo:";

            txtMontoObjetivo.BackColor = Color.White;
            txtMontoObjetivo.Font = new Font("Segoe UI", 11F);
            txtMontoObjetivo.Location = new Point(150, 71);
            txtMontoObjetivo.Name = "txtMontoObjetivo";
            txtMontoObjetivo.PlaceholderText = "0.00";
            txtMontoObjetivo.Size = new Size(350, 27);
            txtMontoObjetivo.TabIndex = 6;

            lblAhorrado.AutoSize = true;
            lblAhorrado.Font = new Font("Segoe UI", 10F);
            lblAhorrado.Location = new Point(550, 76);
            lblAhorrado.Name = "lblAhorrado";
            lblAhorrado.Size = new Size(67, 19);
            lblAhorrado.TabIndex = 7;
            lblAhorrado.Text = "Ahorrado:";

            txtAhorrado.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtAhorrado.BackColor = Color.FromArgb(245, 248, 246);
            txtAhorrado.Font = new Font("Segoe UI", 11F);
            txtAhorrado.Location = new Point(670, 71);
            txtAhorrado.Name = "txtAhorrado";
            txtAhorrado.ReadOnly = true;
            txtAhorrado.Size = new Size(375, 27);
            txtAhorrado.TabIndex = 8;
            txtAhorrado.Text = "0.00";

            lblFechaObjetivo.AutoSize = true;
            lblFechaObjetivo.Font = new Font("Segoe UI", 10F);
            lblFechaObjetivo.Location = new Point(15, 112);
            lblFechaObjetivo.Name = "lblFechaObjetivo";
            lblFechaObjetivo.Size = new Size(98, 19);
            lblFechaObjetivo.TabIndex = 9;
            lblFechaObjetivo.Text = "Fecha objetivo:";

            dtpFechaObjetivo.Checked = false;
            dtpFechaObjetivo.Font = new Font("Segoe UI", 11F);
            dtpFechaObjetivo.Format = DateTimePickerFormat.Short;
            dtpFechaObjetivo.Location = new Point(150, 107);
            dtpFechaObjetivo.Name = "dtpFechaObjetivo";
            dtpFechaObjetivo.ShowCheckBox = true;
            dtpFechaObjetivo.Size = new Size(350, 27);
            dtpFechaObjetivo.TabIndex = 10;

            lblEstado.AutoSize = true;
            lblEstado.Font = new Font("Segoe UI", 10F);
            lblEstado.Location = new Point(550, 112);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(52, 19);
            lblEstado.TabIndex = 11;
            lblEstado.Text = "Estado:";

            cmbEstado.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cmbEstado.BackColor = Color.White;
            cmbEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEstado.Font = new Font("Segoe UI", 11F);
            cmbEstado.FormattingEnabled = true;
            cmbEstado.Items.AddRange(new object[] { "En curso", "Cerrada / Pausada" });
            cmbEstado.Location = new Point(670, 107);
            cmbEstado.Name = "cmbEstado";
            cmbEstado.Size = new Size(375, 28);
            cmbEstado.TabIndex = 12;

            lblDescripcion.AutoSize = true;
            lblDescripcion.Font = new Font("Segoe UI", 10F);
            lblDescripcion.Location = new Point(15, 148);
            lblDescripcion.Name = "lblDescripcion";
            lblDescripcion.Size = new Size(83, 19);
            lblDescripcion.TabIndex = 13;
            lblDescripcion.Text = "Descripción:";

            txtDescripcion.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtDescripcion.BackColor = Color.White;
            txtDescripcion.Font = new Font("Segoe UI", 10.5F);
            txtDescripcion.Location = new Point(150, 143);
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.PlaceholderText = "Reserva para imprevistos.";
            txtDescripcion.Size = new Size(895, 27);
            txtDescripcion.TabIndex = 14;

            btnAgregar.BackColor = Color.FromArgb(0, 107, 40);
            btnAgregar.Cursor = Cursors.Hand;
            btnAgregar.FlatAppearance.BorderSize = 0;
            btnAgregar.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 130, 50);
            btnAgregar.FlatStyle = FlatStyle.Flat;
            btnAgregar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnAgregar.ForeColor = Color.White;
            btnAgregar.Location = new Point(365, 186);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(200, 36);
            btnAgregar.TabIndex = 15;
            btnAgregar.Text = "+   Agregar ahorro";
            btnAgregar.UseVisualStyleBackColor = false;

            btnLimpiar.BackColor = Color.White;
            btnLimpiar.Cursor = Cursors.Hand;
            btnLimpiar.FlatAppearance.MouseOverBackColor = Color.FromArgb(235, 242, 238);
            btnLimpiar.FlatStyle = FlatStyle.Flat;
            btnLimpiar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnLimpiar.ForeColor = Color.FromArgb(8, 22, 63);
            btnLimpiar.Location = new Point(580, 186);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(125, 36);
            btnLimpiar.TabIndex = 16;
            btnLimpiar.Text = "↻   Limpiar";
            btnLimpiar.UseVisualStyleBackColor = false;

            // 
            // dgvMetas
            // 
            dgvMetas.AllowUserToAddRows = false;
            dgvMetas.AllowUserToDeleteRows = false;
            dgvMetas.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgvMetas.BackgroundColor = Color.White;
            dgvMetas.BorderStyle = BorderStyle.FixedSingle;
            dgvMetas.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            headerStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            headerStyle.BackColor = Color.FromArgb(240, 244, 242);
            headerStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            headerStyle.ForeColor = Color.FromArgb(8, 22, 63);
            dgvMetas.ColumnHeadersDefaultCellStyle = headerStyle;
            dgvMetas.ColumnHeadersHeight = 34;
            dgvMetas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvMetas.Columns.AddRange(new DataGridViewColumn[] { colEditar, colEliminar });
            rowStyle.Font = new Font("Segoe UI", 9.5F);
            rowStyle.ForeColor = Color.FromArgb(8, 22, 63);
            rowStyle.SelectionBackColor = Color.FromArgb(215, 240, 225);
            rowStyle.SelectionForeColor = Color.FromArgb(8, 22, 63);
            dgvMetas.DefaultCellStyle = rowStyle;
            dgvMetas.EnableHeadersVisualStyles = false;
            dgvMetas.GridColor = Color.FromArgb(215, 225, 220);
            dgvMetas.Location = new Point(20, 305);
            dgvMetas.MultiSelect = false;
            dgvMetas.Name = "dgvMetas";
            dgvMetas.ReadOnly = true;
            dgvMetas.RowHeadersVisible = false;
            dgvMetas.RowTemplate.Height = 34;
            dgvMetas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMetas.Size = new Size(1064, 165);
            dgvMetas.TabIndex = 2;

            colEditar.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            editBtnStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            editBtnStyle.BackColor = Color.FromArgb(13, 71, 161);
            editBtnStyle.ForeColor = Color.White;
            editBtnStyle.SelectionBackColor = Color.FromArgb(13, 71, 161);
            editBtnStyle.SelectionForeColor = Color.White;
            colEditar.DefaultCellStyle = editBtnStyle;
            colEditar.FlatStyle = FlatStyle.Flat;
            colEditar.HeaderText = "";
            colEditar.Name = "colEditar";
            colEditar.ReadOnly = true;
            colEditar.Resizable = DataGridViewTriState.False;
            colEditar.Text = "Editar";
            colEditar.UseColumnTextForButtonValue = true;
            colEditar.Width = 75;

            colEliminar.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            deleteBtnStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            deleteBtnStyle.BackColor = Color.FromArgb(211, 47, 47);
            deleteBtnStyle.ForeColor = Color.White;
            deleteBtnStyle.SelectionBackColor = Color.FromArgb(211, 47, 47);
            deleteBtnStyle.SelectionForeColor = Color.White;
            colEliminar.DefaultCellStyle = deleteBtnStyle;
            colEliminar.FlatStyle = FlatStyle.Flat;
            colEliminar.HeaderText = "";
            colEliminar.Name = "colEliminar";
            colEliminar.ReadOnly = true;
            colEliminar.Resizable = DataGridViewTriState.False;
            colEliminar.Text = "Eliminar";
            colEliminar.UseColumnTextForButtonValue = true;
            colEliminar.Width = 85;

            // 
            // lblAportesTitulo y btnRegistrarAporte
            // 
            lblAportesTitulo.AutoSize = true;
            lblAportesTitulo.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblAportesTitulo.ForeColor = Color.FromArgb(8, 22, 63);
            lblAportesTitulo.Location = new Point(20, 480);
            lblAportesTitulo.Name = "lblAportesTitulo";
            lblAportesTitulo.Size = new Size(238, 20);
            lblAportesTitulo.TabIndex = 3;
            lblAportesTitulo.Text = "Aportes del ahorro seleccionado";

            btnRegistrarAporte.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnRegistrarAporte.BackColor = Color.FromArgb(0, 107, 40);
            btnRegistrarAporte.Cursor = Cursors.Hand;
            btnRegistrarAporte.FlatAppearance.BorderSize = 0;
            btnRegistrarAporte.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 130, 50);
            btnRegistrarAporte.FlatStyle = FlatStyle.Flat;
            btnRegistrarAporte.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnRegistrarAporte.ForeColor = Color.White;
            btnRegistrarAporte.Location = new Point(924, 475);
            btnRegistrarAporte.Name = "btnRegistrarAporte";
            btnRegistrarAporte.Size = new Size(160, 30);
            btnRegistrarAporte.TabIndex = 4;
            btnRegistrarAporte.Text = "+   Registrar aporte";
            btnRegistrarAporte.UseVisualStyleBackColor = false;

            // 
            // dgvAportes
            // 
            dgvAportes.AllowUserToAddRows = false;
            dgvAportes.AllowUserToDeleteRows = false;
            dgvAportes.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvAportes.BackgroundColor = Color.White;
            dgvAportes.BorderStyle = BorderStyle.FixedSingle;
            dgvAportes.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvAportes.ColumnHeadersDefaultCellStyle = headerStyle;
            dgvAportes.ColumnHeadersHeight = 32;
            dgvAportes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvAportes.Columns.AddRange(new DataGridViewColumn[] { colEditarAporte, colEliminarAporte });
            dgvAportes.DefaultCellStyle = rowStyle;
            dgvAportes.EnableHeadersVisualStyles = false;
            dgvAportes.GridColor = Color.FromArgb(215, 225, 220);
            dgvAportes.Location = new Point(20, 512);
            dgvAportes.MultiSelect = false;
            dgvAportes.Name = "dgvAportes";
            dgvAportes.ReadOnly = true;
            dgvAportes.RowHeadersVisible = false;
            dgvAportes.RowTemplate.Height = 32;
            dgvAportes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAportes.Size = new Size(1064, 150);
            dgvAportes.TabIndex = 5;

            colEditarAporte.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            editAporteBtnStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            editAporteBtnStyle.BackColor = Color.FromArgb(13, 71, 161);
            editAporteBtnStyle.ForeColor = Color.White;
            editAporteBtnStyle.SelectionBackColor = Color.FromArgb(13, 71, 161);
            editAporteBtnStyle.SelectionForeColor = Color.White;
            colEditarAporte.DefaultCellStyle = editAporteBtnStyle;
            colEditarAporte.FlatStyle = FlatStyle.Flat;
            colEditarAporte.HeaderText = "";
            colEditarAporte.Name = "colEditarAporte";
            colEditarAporte.ReadOnly = true;
            colEditarAporte.Resizable = DataGridViewTriState.False;
            colEditarAporte.Text = "Editar";
            colEditarAporte.UseColumnTextForButtonValue = true;
            colEditarAporte.Width = 75;

            colEliminarAporte.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            deleteAporteBtnStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            deleteAporteBtnStyle.BackColor = Color.FromArgb(211, 47, 47);
            deleteAporteBtnStyle.ForeColor = Color.White;
            deleteAporteBtnStyle.SelectionBackColor = Color.FromArgb(211, 47, 47);
            deleteAporteBtnStyle.SelectionForeColor = Color.White;
            colEliminarAporte.DefaultCellStyle = deleteAporteBtnStyle;
            colEliminarAporte.FlatStyle = FlatStyle.Flat;
            colEliminarAporte.HeaderText = "";
            colEliminarAporte.Name = "colEliminarAporte";
            colEliminarAporte.ReadOnly = true;
            colEliminarAporte.Resizable = DataGridViewTriState.False;
            colEliminarAporte.Text = "Eliminar";
            colEliminarAporte.UseColumnTextForButtonValue = true;
            colEliminarAporte.Width = 85;

            // 
            // FrmAhorros
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(226, 245, 235);
            ClientSize = new Size(1304, 680);
            Controls.Add(pnlContenido);
            Controls.Add(pnlMenu);
            Font = new Font("Segoe UI", 9F);
            ForeColor = Color.FromArgb(8, 22, 63);
            MinimumSize = new Size(1320, 680);
            Name = "FrmAhorros";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "BolsilloFeliz - Ahorros";

            pnlMenu.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            pnlContenido.ResumeLayout(false);
            pnlContenido.PerformLayout();
            pnlSuperior.ResumeLayout(false);
            pnlSuperior.PerformLayout();
            pnlFormulario.ResumeLayout(false);
            pnlFormulario.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMetas).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvAportes).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlMenu;
        private PictureBox picLogo;
        private Button btnDashboard;
        private Button btnCuentas;
        private Button btnTransacciones;
        private Button btnTransferencias;
        private Button btnCategorias;
        private Button btnPresupuestos;
        private Button btnAhorros;
        private Button btnDeudas;
        private Button btnPrestamos;
        private Button btnEntidades;
        private Button btnMonedas;

        private Panel pnlContenido;
        private Panel pnlSuperior;
        private Label lblTitulo;
        private Label lblUsuario;
        private Button btnCerrarSesion;

        private Panel pnlFormulario;
        private Label lblNuevoAhorro;
        private Label lblNombre;
        private TextBox txtNombre;
        private Label lblMoneda;
        private ComboBox cmbMoneda;
        private Label lblObjetivo;
        private TextBox txtMontoObjetivo;
        private Label lblAhorrado;
        private TextBox txtAhorrado;
        private Label lblFechaObjetivo;
        private DateTimePicker dtpFechaObjetivo;
        private Label lblEstado;
        private ComboBox cmbEstado;
        private Label lblDescripcion;
        private TextBox txtDescripcion;
        private Button btnAgregar;
        private Button btnLimpiar;

        private DataGridView dgvMetas;
        private DataGridViewButtonColumn colEditar;
        private DataGridViewButtonColumn colEliminar;

        private Label lblAportesTitulo;
        private Button btnRegistrarAporte;
        private DataGridView dgvAportes;
        private DataGridViewButtonColumn colEditarAporte;
        private DataGridViewButtonColumn colEliminarAporte;
    }
}