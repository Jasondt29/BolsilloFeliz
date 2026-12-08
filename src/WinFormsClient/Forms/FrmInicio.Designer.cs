namespace WinFormsClient.Forms
{
    partial class FrmInicio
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmInicio));
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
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
            pictureBox1 = new PictureBox();
            pnlSuperior = new Panel();
            lblTitulo = new Label();
            lblUsuario = new Label();
            btnCerrarSesion = new Button();
            pnlContenido = new Panel();
            dgvUltimas = new DataGridView();
            lblMovimientosTitulo = new Label();
            dgvSaldos = new DataGridView();
            lblSaldosTitulo = new Label();
            pnlCardGastos = new Panel();
            lblValorGastos = new Label();
            lblTituloGastos = new Label();
            pnlCardIngresos = new Panel();
            lblValorIngresos = new Label();
            lblTituloIngresos = new Label();
            pnlCardSaldo = new Panel();
            lblValorSaldo = new Label();
            lblTituloSaldo = new Label();
            pnlMenu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            pnlSuperior.SuspendLayout();
            pnlContenido.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUltimas).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvSaldos).BeginInit();
            pnlCardGastos.SuspendLayout();
            pnlCardIngresos.SuspendLayout();
            pnlCardSaldo.SuspendLayout();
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
            pnlMenu.Controls.Add(pictureBox1);
            pnlMenu.Dock = DockStyle.Left;
            pnlMenu.Location = new Point(0, 0);
            pnlMenu.Name = "pnlMenu";
            pnlMenu.Size = new Size(200, 653);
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
            btnTransferencias.Cursor = Cursors.Hand;
            btnTransferencias.FlatAppearance.BorderSize = 0;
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
            btnInicio.BackColor = Color.FromArgb(0, 136, 63);
            btnInicio.Cursor = Cursors.Hand;
            btnInicio.FlatAppearance.BorderSize = 0;
            btnInicio.FlatStyle = FlatStyle.Flat;
            btnInicio.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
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
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(15, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(170, 85);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // pnlSuperior
            // 
            pnlSuperior.BackColor = Color.FromArgb(8, 69, 42);
            pnlSuperior.Controls.Add(lblTitulo);
            pnlSuperior.Controls.Add(lblUsuario);
            pnlSuperior.Controls.Add(btnCerrarSesion);
            pnlSuperior.Dock = DockStyle.Top;
            pnlSuperior.Location = new Point(200, 0);
            pnlSuperior.Name = "pnlSuperior";
            pnlSuperior.Size = new Size(1054, 52);
            pnlSuperior.TabIndex = 1;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(20, 12);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(64, 28);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Inicio";
            // 
            // lblUsuario
            // 
            lblUsuario.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblUsuario.Font = new Font("Segoe UI", 10.5F);
            lblUsuario.ForeColor = Color.White;
            lblUsuario.Location = new Point(610, 15);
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
            btnCerrarSesion.Location = new Point(905, 10);
            btnCerrarSesion.Name = "btnCerrarSesion";
            btnCerrarSesion.Size = new Size(125, 32);
            btnCerrarSesion.TabIndex = 2;
            btnCerrarSesion.Text = "Cerrar sesión";
            btnCerrarSesion.UseVisualStyleBackColor = false;
            // 
            // pnlContenido
            // 
            pnlContenido.BackColor = Color.FromArgb(226, 245, 235);
            pnlContenido.Controls.Add(dgvUltimas);
            pnlContenido.Controls.Add(lblMovimientosTitulo);
            pnlContenido.Controls.Add(dgvSaldos);
            pnlContenido.Controls.Add(lblSaldosTitulo);
            pnlContenido.Controls.Add(pnlCardGastos);
            pnlContenido.Controls.Add(pnlCardIngresos);
            pnlContenido.Controls.Add(pnlCardSaldo);
            pnlContenido.Dock = DockStyle.Fill;
            pnlContenido.Location = new Point(200, 52);
            pnlContenido.Name = "pnlContenido";
            pnlContenido.Size = new Size(1054, 601);
            pnlContenido.TabIndex = 2;
            // 
            // dgvUltimas
            // 
            dgvUltimas.AllowUserToAddRows = false;
            dgvUltimas.AllowUserToDeleteRows = false;
            dgvUltimas.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvUltimas.BackgroundColor = Color.White;
            dgvUltimas.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(240, 244, 242);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(8, 22, 63);
            dgvUltimas.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvUltimas.ColumnHeadersHeight = 34;
            dgvUltimas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9.5F);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(8, 22, 63);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(215, 240, 225);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(8, 22, 63);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvUltimas.DefaultCellStyle = dataGridViewCellStyle2;
            dgvUltimas.EnableHeadersVisualStyles = false;
            dgvUltimas.GridColor = Color.FromArgb(215, 225, 220);
            dgvUltimas.Location = new Point(20, 378);
            dgvUltimas.MultiSelect = false;
            dgvUltimas.Name = "dgvUltimas";
            dgvUltimas.ReadOnly = true;
            dgvUltimas.RowHeadersVisible = false;
            dgvUltimas.RowTemplate.Height = 32;
            dgvUltimas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUltimas.Size = new Size(1010, 200);
            dgvUltimas.TabIndex = 4;
            // 
            // lblMovimientosTitulo
            // 
            lblMovimientosTitulo.AutoSize = true;
            lblMovimientosTitulo.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            lblMovimientosTitulo.ForeColor = Color.FromArgb(8, 22, 63);
            lblMovimientosTitulo.Location = new Point(20, 350);
            lblMovimientosTitulo.Name = "lblMovimientosTitulo";
            lblMovimientosTitulo.Size = new Size(175, 21);
            lblMovimientosTitulo.TabIndex = 5;
            lblMovimientosTitulo.Text = "Últimos movimientos";
            // 
            // dgvSaldos
            // 
            dgvSaldos.AllowUserToAddRows = false;
            dgvSaldos.AllowUserToDeleteRows = false;
            dgvSaldos.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgvSaldos.BackgroundColor = Color.White;
            dgvSaldos.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvSaldos.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvSaldos.ColumnHeadersHeight = 34;
            dgvSaldos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.Window;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9.5F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(8, 22, 63);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(215, 240, 225);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(8, 22, 63);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvSaldos.DefaultCellStyle = dataGridViewCellStyle3;
            dgvSaldos.EnableHeadersVisualStyles = false;
            dgvSaldos.GridColor = Color.FromArgb(215, 225, 220);
            dgvSaldos.Location = new Point(20, 160);
            dgvSaldos.MultiSelect = false;
            dgvSaldos.Name = "dgvSaldos";
            dgvSaldos.ReadOnly = true;
            dgvSaldos.RowHeadersVisible = false;
            dgvSaldos.RowTemplate.Height = 32;
            dgvSaldos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSaldos.Size = new Size(1010, 175);
            dgvSaldos.TabIndex = 3;
            // 
            // lblSaldosTitulo
            // 
            lblSaldosTitulo.AutoSize = true;
            lblSaldosTitulo.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            lblSaldosTitulo.ForeColor = Color.FromArgb(8, 22, 63);
            lblSaldosTitulo.Location = new Point(20, 132);
            lblSaldosTitulo.Name = "lblSaldosTitulo";
            lblSaldosTitulo.Size = new Size(146, 21);
            lblSaldosTitulo.TabIndex = 6;
            lblSaldosTitulo.Text = "Saldos por cuenta";
            // 
            // pnlCardGastos
            // 
            pnlCardGastos.BackColor = Color.White;
            pnlCardGastos.BorderStyle = BorderStyle.FixedSingle;
            pnlCardGastos.Controls.Add(lblValorGastos);
            pnlCardGastos.Controls.Add(lblTituloGastos);
            pnlCardGastos.Location = new Point(710, 20);
            pnlCardGastos.Name = "pnlCardGastos";
            pnlCardGastos.Size = new Size(320, 95);
            pnlCardGastos.TabIndex = 2;
            // 
            // lblValorGastos
            // 
            lblValorGastos.AutoSize = true;
            lblValorGastos.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblValorGastos.ForeColor = Color.FromArgb(200, 35, 51);
            lblValorGastos.Location = new Point(16, 44);
            lblValorGastos.Name = "lblValorGastos";
            lblValorGastos.Size = new Size(118, 32);
            lblValorGastos.TabIndex = 0;
            lblValorGastos.Text = "RD$ 0.00";
            // 
            // lblTituloGastos
            // 
            lblTituloGastos.AutoSize = true;
            lblTituloGastos.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTituloGastos.ForeColor = Color.FromArgb(80, 95, 110);
            lblTituloGastos.Location = new Point(16, 14);
            lblTituloGastos.Name = "lblTituloGastos";
            lblTituloGastos.Size = new Size(188, 19);
            lblTituloGastos.TabIndex = 1;
            lblTituloGastos.Text = "Gastos (últimas 8 semanas)";
            // 
            // pnlCardIngresos
            // 
            pnlCardIngresos.BackColor = Color.White;
            pnlCardIngresos.BorderStyle = BorderStyle.FixedSingle;
            pnlCardIngresos.Controls.Add(lblValorIngresos);
            pnlCardIngresos.Controls.Add(lblTituloIngresos);
            pnlCardIngresos.Location = new Point(365, 20);
            pnlCardIngresos.Name = "pnlCardIngresos";
            pnlCardIngresos.Size = new Size(320, 95);
            pnlCardIngresos.TabIndex = 1;
            // 
            // lblValorIngresos
            // 
            lblValorIngresos.AutoSize = true;
            lblValorIngresos.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblValorIngresos.ForeColor = Color.FromArgb(0, 136, 63);
            lblValorIngresos.Location = new Point(16, 44);
            lblValorIngresos.Name = "lblValorIngresos";
            lblValorIngresos.Size = new Size(118, 32);
            lblValorIngresos.TabIndex = 0;
            lblValorIngresos.Text = "RD$ 0.00";
            // 
            // lblTituloIngresos
            // 
            lblTituloIngresos.AutoSize = true;
            lblTituloIngresos.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTituloIngresos.ForeColor = Color.FromArgb(80, 95, 110);
            lblTituloIngresos.Location = new Point(16, 14);
            lblTituloIngresos.Name = "lblTituloIngresos";
            lblTituloIngresos.Size = new Size(200, 19);
            lblTituloIngresos.TabIndex = 1;
            lblTituloIngresos.Text = "Ingresos (últimas 8 semanas)";
            // 
            // pnlCardSaldo
            // 
            pnlCardSaldo.BackColor = Color.White;
            pnlCardSaldo.BorderStyle = BorderStyle.FixedSingle;
            pnlCardSaldo.Controls.Add(lblValorSaldo);
            pnlCardSaldo.Controls.Add(lblTituloSaldo);
            pnlCardSaldo.Location = new Point(20, 20);
            pnlCardSaldo.Name = "pnlCardSaldo";
            pnlCardSaldo.Size = new Size(320, 95);
            pnlCardSaldo.TabIndex = 0;
            // 
            // lblValorSaldo
            // 
            lblValorSaldo.AutoSize = true;
            lblValorSaldo.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblValorSaldo.ForeColor = Color.FromArgb(8, 22, 63);
            lblValorSaldo.Location = new Point(16, 44);
            lblValorSaldo.Name = "lblValorSaldo";
            lblValorSaldo.Size = new Size(118, 32);
            lblValorSaldo.TabIndex = 0;
            lblValorSaldo.Text = "RD$ 0.00";
            // 
            // lblTituloSaldo
            // 
            lblTituloSaldo.AutoSize = true;
            lblTituloSaldo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTituloSaldo.ForeColor = Color.FromArgb(80, 95, 110);
            lblTituloSaldo.Location = new Point(16, 14);
            lblTituloSaldo.Name = "lblTituloSaldo";
            lblTituloSaldo.Size = new Size(156, 19);
            lblTituloSaldo.TabIndex = 1;
            lblTituloSaldo.Text = "Saldo total en cuentas";
            // 
            // FrmInicio
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(226, 245, 235);
            ClientSize = new Size(1254, 653);
            Controls.Add(pnlContenido);
            Controls.Add(pnlSuperior);
            Controls.Add(pnlMenu);
            Font = new Font("Segoe UI", 9F);
            ForeColor = Color.FromArgb(8, 22, 63);
            MinimumSize = new Size(1270, 653);
            Name = "FrmInicio";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "BolsilloFeliz - Inicio";
            pnlMenu.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            pnlSuperior.ResumeLayout(false);
            pnlSuperior.PerformLayout();
            pnlContenido.ResumeLayout(false);
            pnlContenido.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUltimas).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvSaldos).EndInit();
            pnlCardGastos.ResumeLayout(false);
            pnlCardGastos.PerformLayout();
            pnlCardIngresos.ResumeLayout(false);
            pnlCardIngresos.PerformLayout();
            pnlCardSaldo.ResumeLayout(false);
            pnlCardSaldo.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlMenu;
        private PictureBox pictureBox1;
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

        private Panel pnlSuperior;
        private Label lblTitulo;
        private Label lblUsuario;
        private Button btnCerrarSesion;

        private Panel pnlContenido;
        private Panel pnlCardSaldo;
        private Label lblTituloSaldo;
        private Label lblValorSaldo;
        private Panel pnlCardIngresos;
        private Label lblTituloIngresos;
        private Label lblValorIngresos;
        private Panel pnlCardGastos;
        private Label lblTituloGastos;
        private Label lblValorGastos;
        private Label lblSaldosTitulo;
        private DataGridView dgvSaldos;
        private Label lblMovimientosTitulo;
        private DataGridView dgvUltimas;
    }
}