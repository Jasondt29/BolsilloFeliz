namespace WinFormsClient.Forms
{
    partial class FrmCuentas
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle headerStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle rowStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle editBtnStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle deleteBtnStyle = new DataGridViewCellStyle();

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
            lblNuevaCuenta = new Label();
            lblNombre = new Label();
            txtNombre = new TextBox();
            lblTipo = new Label();
            cmbTipo = new ComboBox();
            lblMoneda = new Label();
            cmbMoneda = new ComboBox();
            lblSaldoInicial = new Label();
            txtSaldoInicial = new TextBox();
            lblDescripcion = new Label();
            txtDescripcion = new TextBox();
            btnAgregar = new Button();
            btnLimpiar = new Button();

            dgvCuentas = new DataGridView();
            colEditar = new DataGridViewButtonColumn();
            colEliminar = new DataGridViewButtonColumn();

            pnlMenu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            pnlContenido.SuspendLayout();
            pnlSuperior.SuspendLayout();
            pnlFormulario.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCuentas).BeginInit();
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
            pnlMenu.Size = new Size(200, 600);
            pnlMenu.TabIndex = 0;

            // 
            // picLogo
            // 
            picLogo.BackColor = Color.Transparent;
            picLogo.Image = Properties.Resources.Logo;
            picLogo.Location = new Point(15, 12);
            picLogo.Name = "picLogo";
            picLogo.Size = new Size(170, 88);
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picLogo.TabIndex = 0;
            picLogo.TabStop = false;

            // 
            // btnDashboard
            // 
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

            // 
            // btnCuentas
            // 
            btnCuentas.BackColor = Color.FromArgb(0, 136, 63);
            btnCuentas.Cursor = Cursors.Hand;
            btnCuentas.FlatAppearance.BorderSize = 0;
            btnCuentas.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 150, 65);
            btnCuentas.FlatStyle = FlatStyle.Flat;
            btnCuentas.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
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
            // btnTransacciones
            // 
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

            // 
            // btnTransferencias
            // 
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

            // 
            // btnCategorias
            // 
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

            // 
            // btnPresupuestos
            // 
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

            // 
            // btnAhorros
            // 
            btnAhorros.BackColor = Color.FromArgb(8, 69, 42);
            btnAhorros.Cursor = Cursors.Hand;
            btnAhorros.FlatAppearance.BorderSize = 0;
            btnAhorros.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 107, 40);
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
            // btnDeudas
            // 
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

            // 
            // btnPrestamos
            // 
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

            // 
            // btnEntidades
            // 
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

            // 
            // btnMonedas
            // 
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
            pnlContenido.Controls.Add(dgvCuentas);
            pnlContenido.Controls.Add(pnlFormulario);
            pnlContenido.Controls.Add(pnlSuperior);
            pnlContenido.Dock = DockStyle.Fill;
            pnlContenido.Location = new Point(200, 0);
            pnlContenido.Name = "pnlContenido";
            pnlContenido.Size = new Size(1104, 600);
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

            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(20, 12);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(88, 28);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Cuentas";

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
            // pnlFormulario
            // 
            pnlFormulario.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlFormulario.BackColor = Color.FromArgb(226, 245, 235);
            pnlFormulario.Controls.Add(lblNuevaCuenta);
            pnlFormulario.Controls.Add(lblNombre);
            pnlFormulario.Controls.Add(txtNombre);
            pnlFormulario.Controls.Add(lblTipo);
            pnlFormulario.Controls.Add(cmbTipo);
            pnlFormulario.Controls.Add(lblMoneda);
            pnlFormulario.Controls.Add(cmbMoneda);
            pnlFormulario.Controls.Add(lblSaldoInicial);
            pnlFormulario.Controls.Add(txtSaldoInicial);
            pnlFormulario.Controls.Add(lblDescripcion);
            pnlFormulario.Controls.Add(txtDescripcion);
            pnlFormulario.Controls.Add(btnAgregar);
            pnlFormulario.Controls.Add(btnLimpiar);
            pnlFormulario.Location = new Point(20, 62);
            pnlFormulario.Name = "pnlFormulario";
            pnlFormulario.Size = new Size(1064, 225);
            pnlFormulario.TabIndex = 1;

            // 
            // lblNuevaCuenta
            // 
            lblNuevaCuenta.AutoSize = true;
            lblNuevaCuenta.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
            lblNuevaCuenta.ForeColor = Color.FromArgb(8, 22, 63);
            lblNuevaCuenta.Location = new Point(15, 5);
            lblNuevaCuenta.Name = "lblNuevaCuenta";
            lblNuevaCuenta.Size = new Size(118, 23);
            lblNuevaCuenta.TabIndex = 0;
            lblNuevaCuenta.Text = "Nueva cuenta";

            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Font = new Font("Segoe UI", 10F);
            lblNombre.Location = new Point(15, 42);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(60, 19);
            lblNombre.TabIndex = 1;
            lblNombre.Text = "Nombre:";

            // 
            // txtNombre
            // 
            txtNombre.BackColor = Color.White;
            txtNombre.Font = new Font("Segoe UI", 11F);
            txtNombre.Location = new Point(150, 37);
            txtNombre.Name = "txtNombre";
            txtNombre.PlaceholderText = "Ej: Cuenta Corriente";
            txtNombre.Size = new Size(350, 27);
            txtNombre.TabIndex = 2;

            // 
            // lblTipo
            // 
            lblTipo.AutoSize = true;
            lblTipo.Font = new Font("Segoe UI", 10F);
            lblTipo.Location = new Point(550, 42);
            lblTipo.Name = "lblTipo";
            lblTipo.Size = new Size(38, 19);
            lblTipo.TabIndex = 3;
            lblTipo.Text = "Tipo:";

            // 
            // cmbTipo
            // 
            cmbTipo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cmbTipo.BackColor = Color.White;
            cmbTipo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTipo.Font = new Font("Segoe UI", 11F);
            cmbTipo.FormattingEnabled = true;
            cmbTipo.Location = new Point(670, 37);
            cmbTipo.Name = "cmbTipo";
            cmbTipo.Size = new Size(375, 28);
            cmbTipo.TabIndex = 4;

            // 
            // lblMoneda
            // 
            lblMoneda.AutoSize = true;
            lblMoneda.Font = new Font("Segoe UI", 10F);
            lblMoneda.Location = new Point(15, 80);
            lblMoneda.Name = "lblMoneda";
            lblMoneda.Size = new Size(63, 19);
            lblMoneda.TabIndex = 5;
            lblMoneda.Text = "Moneda:";

            // 
            // cmbMoneda
            // 
            cmbMoneda.BackColor = Color.White;
            cmbMoneda.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMoneda.Font = new Font("Segoe UI", 11F);
            cmbMoneda.FormattingEnabled = true;
            cmbMoneda.Location = new Point(150, 75);
            cmbMoneda.Name = "cmbMoneda";
            cmbMoneda.Size = new Size(350, 28);
            cmbMoneda.TabIndex = 6;

            // 
            // lblSaldoInicial
            // 
            lblSaldoInicial.AutoSize = true;
            lblSaldoInicial.Font = new Font("Segoe UI", 10F);
            lblSaldoInicial.Location = new Point(550, 80);
            lblSaldoInicial.Name = "lblSaldoInicial";
            lblSaldoInicial.Size = new Size(99, 19);
            lblSaldoInicial.TabIndex = 7;
            lblSaldoInicial.Text = "Saldo apertura:";

            // 
            // txtSaldoInicial
            // 
            txtSaldoInicial.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtSaldoInicial.BackColor = Color.White;
            txtSaldoInicial.Font = new Font("Segoe UI", 11F);
            txtSaldoInicial.Location = new Point(670, 75);
            txtSaldoInicial.Name = "txtSaldoInicial";
            txtSaldoInicial.PlaceholderText = "0.00";
            txtSaldoInicial.Size = new Size(375, 27);
            txtSaldoInicial.TabIndex = 8;

            // 
            // lblDescripcion
            // 
            lblDescripcion.AutoSize = true;
            lblDescripcion.Font = new Font("Segoe UI", 10F);
            lblDescripcion.Location = new Point(15, 118);
            lblDescripcion.Name = "lblDescripcion";
            lblDescripcion.Size = new Size(83, 19);
            lblDescripcion.TabIndex = 9;
            lblDescripcion.Text = "Descripción:";

            // 
            // txtDescripcion
            // 
            txtDescripcion.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtDescripcion.BackColor = Color.White;
            txtDescripcion.Font = new Font("Segoe UI", 10.5F);
            txtDescripcion.Location = new Point(150, 113);
            txtDescripcion.Multiline = true;
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.PlaceholderText = "Cuenta principal para gastos diarios.";
            txtDescripcion.ScrollBars = ScrollBars.Vertical;
            txtDescripcion.Size = new Size(895, 44);
            txtDescripcion.TabIndex = 10;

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
            btnAgregar.Location = new Point(365, 172);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(200, 36);
            btnAgregar.TabIndex = 11;
            btnAgregar.Text = "+   Agregar cuenta";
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
            btnLimpiar.Location = new Point(580, 172);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(125, 36);
            btnLimpiar.TabIndex = 12;
            btnLimpiar.Text = "↻   Limpiar";
            btnLimpiar.UseVisualStyleBackColor = false;

            // 
            // dgvCuentas
            // 
            dgvCuentas.AllowUserToAddRows = false;
            dgvCuentas.AllowUserToDeleteRows = false;
            dgvCuentas.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvCuentas.BackgroundColor = Color.White;
            dgvCuentas.BorderStyle = BorderStyle.FixedSingle;
            dgvCuentas.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            headerStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            headerStyle.BackColor = Color.FromArgb(240, 244, 242);
            headerStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            headerStyle.ForeColor = Color.FromArgb(8, 22, 63);
            dgvCuentas.ColumnHeadersDefaultCellStyle = headerStyle;
            dgvCuentas.ColumnHeadersHeight = 38;
            dgvCuentas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvCuentas.Columns.AddRange(new DataGridViewColumn[] { colEditar, colEliminar });
            rowStyle.Font = new Font("Segoe UI", 9.5F);
            rowStyle.ForeColor = Color.FromArgb(8, 22, 63);
            rowStyle.SelectionBackColor = Color.FromArgb(215, 240, 225);
            rowStyle.SelectionForeColor = Color.FromArgb(8, 22, 63);
            dgvCuentas.DefaultCellStyle = rowStyle;
            dgvCuentas.EnableHeadersVisualStyles = false;
            dgvCuentas.GridColor = Color.FromArgb(215, 225, 220);
            dgvCuentas.Location = new Point(20, 295);
            dgvCuentas.MultiSelect = false;
            dgvCuentas.Name = "dgvCuentas";
            dgvCuentas.ReadOnly = true;
            dgvCuentas.RowHeadersVisible = false;
            dgvCuentas.RowTemplate.Height = 38;
            dgvCuentas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCuentas.Size = new Size(1064, 285);
            dgvCuentas.TabIndex = 2;

            // 
            // colEditar
            // 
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
            colEditar.Width = 80;

            // 
            // colEliminar
            // 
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
            colEliminar.Width = 90;

            // 
            // FrmCuentas
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(226, 245, 235);
            ClientSize = new Size(1304, 600);
            Controls.Add(pnlContenido);
            Controls.Add(pnlMenu);
            Font = new Font("Segoe UI", 9F);
            ForeColor = Color.FromArgb(8, 22, 63);
            MinimumSize = new Size(1320, 600);
            Name = "FrmCuentas";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "BolsilloFeliz - Cuentas";

            pnlMenu.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            pnlContenido.ResumeLayout(false);
            pnlSuperior.ResumeLayout(false);
            pnlSuperior.PerformLayout();
            pnlFormulario.ResumeLayout(false);
            pnlFormulario.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCuentas).EndInit();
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
        private Label lblNuevaCuenta;
        private Label lblNombre;
        private TextBox txtNombre;
        private Label lblTipo;
        private ComboBox cmbTipo;
        private Label lblMoneda;
        private ComboBox cmbMoneda;
        private Label lblSaldoInicial;
        private TextBox txtSaldoInicial;
        private Label lblDescripcion;
        private TextBox txtDescripcion;
        private Button btnAgregar;
        private Button btnLimpiar;

        private DataGridView dgvCuentas;
        private DataGridViewButtonColumn colEditar;
        private DataGridViewButtonColumn colEliminar;
    }
}