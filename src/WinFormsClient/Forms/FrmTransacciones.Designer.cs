using WinFormsClient.Forms;
using WinFormsClient.Properties;

namespace WinFormsClient.Forms
{
    partial class FrmTransacciones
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmTransacciones));
            pnlContenido = new Panel();
            dgvTransacciones = new DataGridView();
            colFecha = new DataGridViewTextBoxColumn();
            colNombre = new DataGridViewTextBoxColumn();
            colTipo = new DataGridViewTextBoxColumn();
            colMonto = new DataGridViewTextBoxColumn();
            colCuenta = new DataGridViewTextBoxColumn();
            colEstado = new DataGridViewTextBoxColumn();
            colEditar = new DataGridViewButtonColumn();
            colEliminar = new DataGridViewButtonColumn();
            pnlFormulario = new Panel();
            dtpFecha = new DateTimePicker();
            lblFecha = new Label();
            cmbCuenta = new ComboBox();
            lblCuenta = new Label();
            cmbEstado = new ComboBox();
            lblEstado = new Label();
            cmbCatrgoria = new ComboBox();
            lblCategoria = new Label();
            nudMonto = new NumericUpDown();
            lblMonto = new Label();
            btnAgregar = new Button();
            textDescripcion = new TextBox();
            lblDescripcion = new Label();
            cmbTipo = new ComboBox();
            lblTipo = new Label();
            textNombre = new TextBox();
            lblNombre = new Label();
            lblNuevaTransaccion = new Label();
            pnlSuperior = new Panel();
            btnCerrarSesion = new Button();
            lblUsuario = new Label();
            lblTitulo = new Label();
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
            pnlContenido.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTransacciones).BeginInit();
            pnlFormulario.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudMonto).BeginInit();
            pnlSuperior.SuspendLayout();
            pnlMenu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pnlContenido
            // 
            pnlContenido.Controls.Add(dgvTransacciones);
            pnlContenido.Controls.Add(pnlFormulario);
            pnlContenido.Controls.Add(pnlSuperior);
            pnlContenido.Dock = DockStyle.Fill;
            pnlContenido.Location = new Point(200, 0);
            pnlContenido.Name = "pnlContenido";
            pnlContenido.Size = new Size(1082, 653);
            pnlContenido.TabIndex = 1;
            // 
            // dgvTransacciones
            // 
            dgvTransacciones.AllowUserToAddRows = false;
            dgvTransacciones.AllowUserToDeleteRows = false;
            dgvTransacciones.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(242, 247, 244);
            dgvTransacciones.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvTransacciones.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvTransacciones.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTransacciones.BackgroundColor = Color.White;
            dgvTransacciones.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(229, 235, 232);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(8, 22, 63);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(229, 235, 232);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(8, 22, 63);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvTransacciones.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvTransacciones.ColumnHeadersHeight = 36;
            dgvTransacciones.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvTransacciones.Columns.AddRange(new DataGridViewColumn[] { colFecha, colNombre, colTipo, colMonto, colCuenta, colEstado, colEditar, colEliminar });
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = Color.White;
            dataGridViewCellStyle5.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle5.ForeColor = Color.FromArgb(8, 22, 63);
            dataGridViewCellStyle5.SelectionBackColor = Color.FromArgb(205, 235, 216);
            dataGridViewCellStyle5.SelectionForeColor = Color.FromArgb(8, 22, 63);
            dataGridViewCellStyle5.WrapMode = DataGridViewTriState.False;
            dgvTransacciones.DefaultCellStyle = dataGridViewCellStyle5;
            dgvTransacciones.EnableHeadersVisualStyles = false;
            dgvTransacciones.GridColor = Color.FromArgb(215, 225, 220);
            dgvTransacciones.Location = new Point(20, 325);
            dgvTransacciones.MultiSelect = false;
            dgvTransacciones.Name = "dgvTransacciones";
            dgvTransacciones.ReadOnly = true;
            dgvTransacciones.RowHeadersVisible = false;
            dgvTransacciones.RowHeadersWidth = 51;
            dgvTransacciones.RowTemplate.Height = 38;
            dgvTransacciones.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTransacciones.Size = new Size(1060, 355);
            dgvTransacciones.TabIndex = 4;
            // 
            // colFecha
            // 
            colFecha.FillWeight = 90F;
            colFecha.HeaderText = "Fecha";
            colFecha.MinimumWidth = 95;
            colFecha.Name = "colFecha";
            colFecha.ReadOnly = true;
            // 
            // colNombre
            // 
            colNombre.FillWeight = 140F;
            colNombre.HeaderText = "Nombre";
            colNombre.MinimumWidth = 120;
            colNombre.Name = "colNombre";
            colNombre.ReadOnly = true;
            // 
            // colTipo
            // 
            colTipo.FillWeight = 70F;
            colTipo.HeaderText = "Tipo";
            colTipo.MinimumWidth = 65;
            colTipo.Name = "colTipo";
            colTipo.ReadOnly = true;
            // 
            // colMonto
            // 
            colMonto.FillWeight = 110F;
            colMonto.HeaderText = "Monto";
            colMonto.MinimumWidth = 110;
            colMonto.Name = "colMonto";
            colMonto.ReadOnly = true;
            // 
            // colCuenta
            // 
            colCuenta.FillWeight = 150F;
            colCuenta.HeaderText = "Cuenta";
            colCuenta.MinimumWidth = 140;
            colCuenta.Name = "colCuenta";
            colCuenta.ReadOnly = true;
            // 
            // colEstado
            // 
            colEstado.FillWeight = 110F;
            colEstado.HeaderText = "Estado";
            colEstado.MinimumWidth = 100;
            colEstado.Name = "colEstado";
            colEstado.ReadOnly = true;
            // 
            // colEditar
            // 
            colEditar.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(9, 42, 85);
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle3.ForeColor = Color.White;
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(9, 42, 85);
            dataGridViewCellStyle3.SelectionForeColor = Color.White;
            colEditar.DefaultCellStyle = dataGridViewCellStyle3;
            colEditar.FlatStyle = FlatStyle.Flat;
            colEditar.HeaderText = "";
            colEditar.MinimumWidth = 6;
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
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle4.BackColor = Color.FromArgb(199, 37, 53);
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle4.ForeColor = Color.White;
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(199, 37, 53);
            dataGridViewCellStyle4.SelectionForeColor = Color.White;
            colEliminar.DefaultCellStyle = dataGridViewCellStyle4;
            colEliminar.FlatStyle = FlatStyle.Flat;
            colEliminar.HeaderText = "";
            colEliminar.MinimumWidth = 6;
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
            pnlFormulario.Controls.Add(dtpFecha);
            pnlFormulario.Controls.Add(lblFecha);
            pnlFormulario.Controls.Add(cmbCuenta);
            pnlFormulario.Controls.Add(lblCuenta);
            pnlFormulario.Controls.Add(cmbEstado);
            pnlFormulario.Controls.Add(lblEstado);
            pnlFormulario.Controls.Add(cmbCatrgoria);
            pnlFormulario.Controls.Add(lblCategoria);
            pnlFormulario.Controls.Add(nudMonto);
            pnlFormulario.Controls.Add(lblMonto);
            pnlFormulario.Controls.Add(btnAgregar);
            pnlFormulario.Controls.Add(textDescripcion);
            pnlFormulario.Controls.Add(lblDescripcion);
            pnlFormulario.Controls.Add(cmbTipo);
            pnlFormulario.Controls.Add(lblTipo);
            pnlFormulario.Controls.Add(textNombre);
            pnlFormulario.Controls.Add(lblNombre);
            pnlFormulario.Controls.Add(lblNuevaTransaccion);
            pnlFormulario.Location = new Point(20, 65);
            pnlFormulario.Name = "pnlFormulario";
            pnlFormulario.Size = new Size(1060, 245);
            pnlFormulario.TabIndex = 3;
            // 
            // dtpFecha
            // 
            dtpFecha.CalendarFont = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpFecha.CustomFormat = "dd-MM-yyyy";
            dtpFecha.Format = DateTimePickerFormat.Custom;
            dtpFecha.Location = new Point(680, 117);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(350, 30);
            dtpFecha.TabIndex = 5;
            // 
            // lblFecha
            // 
            lblFecha.AutoSize = true;
            lblFecha.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblFecha.Location = new Point(550, 122);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(61, 25);
            lblFecha.TabIndex = 10;
            lblFecha.Text = "Fecha:";
            // 
            // cmbCuenta
            // 
            cmbCuenta.BackColor = Color.White;
            cmbCuenta.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCuenta.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbCuenta.FormattingEnabled = true;
            cmbCuenta.Location = new Point(680, 77);
            cmbCuenta.Name = "cmbCuenta";
            cmbCuenta.Size = new Size(350, 33);
            cmbCuenta.TabIndex = 3;
            // 
            // lblCuenta
            // 
            lblCuenta.AutoSize = true;
            lblCuenta.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCuenta.Location = new Point(550, 82);
            lblCuenta.Name = "lblCuenta";
            lblCuenta.Size = new Size(71, 25);
            lblCuenta.TabIndex = 9;
            lblCuenta.Text = "Cuenta:";
            // 
            // cmbEstado
            // 
            cmbEstado.BackColor = Color.White;
            cmbEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEstado.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbEstado.FormattingEnabled = true;
            cmbEstado.Items.AddRange(new object[] { "Completa", "Pendiente", "Cancelada" });
            cmbEstado.Location = new Point(150, 157);
            cmbEstado.Name = "cmbEstado";
            cmbEstado.Size = new Size(350, 33);
            cmbEstado.TabIndex = 8;
            // 
            // lblEstado
            // 
            lblEstado.AutoSize = true;
            lblEstado.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblEstado.Location = new Point(15, 162);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(70, 25);
            lblEstado.TabIndex = 7;
            lblEstado.Text = "Estado:";
            // 
            // cmbCatrgoria
            // 
            cmbCatrgoria.BackColor = Color.White;
            cmbCatrgoria.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCatrgoria.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbCatrgoria.FormattingEnabled = true;
            cmbCatrgoria.Items.AddRange(new object[] { "Gasto", "Ingreso" });
            cmbCatrgoria.Location = new Point(150, 117);
            cmbCatrgoria.Name = "cmbCatrgoria";
            cmbCatrgoria.Size = new Size(350, 33);
            cmbCatrgoria.TabIndex = 4;
            // 
            // lblCategoria
            // 
            lblCategoria.AutoSize = true;
            lblCategoria.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCategoria.Location = new Point(15, 122);
            lblCategoria.Name = "lblCategoria";
            lblCategoria.Size = new Size(92, 25);
            lblCategoria.TabIndex = 6;
            lblCategoria.Text = "Categoría:";
            // 
            // nudMonto
            // 
            nudMonto.BorderStyle = BorderStyle.FixedSingle;
            nudMonto.DecimalPlaces = 2;
            nudMonto.Increment = new decimal(new int[] { 1, 0, 0, 131072 });
            nudMonto.Location = new Point(150, 77);
            nudMonto.Maximum = new decimal(new int[] { 999999999, 0, 0, 0 });
            nudMonto.Name = "nudMonto";
            nudMonto.Size = new Size(350, 30);
            nudMonto.TabIndex = 2;
            nudMonto.ThousandsSeparator = true;
            // 
            // lblMonto
            // 
            lblMonto.AutoSize = true;
            lblMonto.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblMonto.Location = new Point(15, 82);
            lblMonto.Name = "lblMonto";
            lblMonto.Size = new Size(70, 25);
            lblMonto.TabIndex = 5;
            lblMonto.Text = "Monto:";
            // 
            // btnAgregar
            // 
            btnAgregar.BackColor = Color.FromArgb(0, 136, 63);
            btnAgregar.Cursor = Cursors.Hand;
            btnAgregar.FlatAppearance.BorderSize = 0;
            btnAgregar.FlatStyle = FlatStyle.Flat;
            btnAgregar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnAgregar.ForeColor = Color.White;
            btnAgregar.Location = new Point(350, 200);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(240, 36);
            btnAgregar.TabIndex = 8;
            btnAgregar.Text = "+      Agregar transacción";
            btnAgregar.UseVisualStyleBackColor = false;
            // 
            // textDescripcion
            // 
            textDescripcion.BackColor = Color.White;
            textDescripcion.BorderStyle = BorderStyle.FixedSingle;
            textDescripcion.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textDescripcion.Location = new Point(680, 157);
            textDescripcion.Name = "textDescripcion";
            textDescripcion.ScrollBars = ScrollBars.Vertical;
            textDescripcion.Size = new Size(350, 31);
            textDescripcion.TabIndex = 7;
            // 
            // lblDescripcion
            // 
            lblDescripcion.AutoSize = true;
            lblDescripcion.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDescripcion.Location = new Point(550, 162);
            lblDescripcion.Name = "lblDescripcion";
            lblDescripcion.Size = new Size(108, 25);
            lblDescripcion.TabIndex = 3;
            lblDescripcion.Text = "Descripción:";
            // 
            // cmbTipo
            // 
            cmbTipo.BackColor = Color.White;
            cmbTipo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTipo.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbTipo.FormattingEnabled = true;
            cmbTipo.Items.AddRange(new object[] { "Gasto", "Ingreso" });
            cmbTipo.Location = new Point(680, 37);
            cmbTipo.Name = "cmbTipo";
            cmbTipo.Size = new Size(350, 33);
            cmbTipo.TabIndex = 1;
            // 
            // lblTipo
            // 
            lblTipo.AutoSize = true;
            lblTipo.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTipo.Location = new Point(550, 42);
            lblTipo.Name = "lblTipo";
            lblTipo.Size = new Size(51, 25);
            lblTipo.TabIndex = 2;
            lblTipo.Text = "Tipo:";
            // 
            // textNombre
            // 
            textNombre.BackColor = Color.White;
            textNombre.BorderStyle = BorderStyle.FixedSingle;
            textNombre.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textNombre.Location = new Point(150, 37);
            textNombre.Name = "textNombre";
            textNombre.Size = new Size(350, 31);
            textNombre.TabIndex = 0;
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblNombre.Location = new Point(15, 42);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(82, 25);
            lblNombre.TabIndex = 1;
            lblNombre.Text = "Nombre:";
            // 
            // lblNuevaTransaccion
            // 
            lblNuevaTransaccion.AutoSize = true;
            lblNuevaTransaccion.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNuevaTransaccion.ForeColor = Color.FromArgb(8, 22, 63);
            lblNuevaTransaccion.Location = new Point(15, 5);
            lblNuevaTransaccion.Name = "lblNuevaTransaccion";
            lblNuevaTransaccion.Size = new Size(190, 28);
            lblNuevaTransaccion.TabIndex = 0;
            lblNuevaTransaccion.Text = "Nueva Transacción";
            // 
            // pnlSuperior
            // 
            pnlSuperior.BackColor = Color.FromArgb(7, 59, 36);
            pnlSuperior.Controls.Add(btnCerrarSesion);
            pnlSuperior.Controls.Add(lblUsuario);
            pnlSuperior.Controls.Add(lblTitulo);
            pnlSuperior.Dock = DockStyle.Top;
            pnlSuperior.Location = new Point(0, 0);
            pnlSuperior.Name = "pnlSuperior";
            pnlSuperior.Size = new Size(1082, 60);
            pnlSuperior.TabIndex = 2;
            // 
            // btnCerrarSesion
            // 
            btnCerrarSesion.BackColor = Color.FromArgb(181, 42, 54);
            btnCerrarSesion.Cursor = Cursors.Hand;
            btnCerrarSesion.FlatAppearance.BorderSize = 0;
            btnCerrarSesion.FlatStyle = FlatStyle.Flat;
            btnCerrarSesion.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCerrarSesion.ForeColor = Color.White;
            btnCerrarSesion.Location = new Point(940, 10);
            btnCerrarSesion.Name = "btnCerrarSesion";
            btnCerrarSesion.Size = new Size(130, 36);
            btnCerrarSesion.TabIndex = 5;
            btnCerrarSesion.Text = "Cerrar sesión";
            btnCerrarSesion.UseVisualStyleBackColor = false;
            // 
            // lblUsuario
            // 
            lblUsuario.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUsuario.ForeColor = Color.White;
            lblUsuario.Location = new Point(696, 10);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(220, 30);
            lblUsuario.TabIndex = 4;
            lblUsuario.Text = "Hola, Juan Perez";
            lblUsuario.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblTitulo
            // 
            lblTitulo.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(20, 10);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(300, 40);
            lblTitulo.TabIndex = 3;
            lblTitulo.Text = "Transacciones";
            lblTitulo.TextAlign = ContentAlignment.MiddleLeft;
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
            pnlMenu.TabIndex = 2;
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
            btnCategorias.BackColor = Color.FromArgb(8, 69, 42);
            btnCategorias.Cursor = Cursors.Hand;
            btnCategorias.FlatAppearance.BorderSize = 0;
            btnCategorias.FlatStyle = FlatStyle.Flat;
            btnCategorias.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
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
            btnTransacciones.BackColor = Color.FromArgb(0, 136, 63);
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
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(15, 10);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(170, 85);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // FrmTransacciones
            // 
            BackColor = Color.FromArgb(226, 245, 235);
            ClientSize = new Size(1282, 653);
            Controls.Add(pnlContenido);
            Controls.Add(pnlMenu);
            Font = new Font("Segoe UI", 10F);
            ForeColor = Color.FromArgb(8, 22, 63);
            MinimumSize = new Size(1200, 650);
            Name = "FrmTransacciones";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "BolsilloFeliz - Transacciones";
            pnlContenido.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvTransacciones).EndInit();
            pnlFormulario.ResumeLayout(false);
            pnlFormulario.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudMonto).EndInit();
            pnlSuperior.ResumeLayout(false);
            pnlMenu.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);

        }

        #endregion
        private Panel pnlContenido;
        private Panel pnlMenu;
        private Button btnEntidades;
        private Button btnPrestamos;
        private Button btnDeudas;
        private Button btnAhorros;
        private Button btnPresupuestos;
        private Button btnCategorias;
        private Button btnTransferencias;
        private Button btnTransacciones;
        private Button btnCuentas;
        private Button btnInicio;
        private PictureBox pictureBox1;
        private Panel pnlSuperior;
        private Button btnCerrarSesion;
        private Label lblUsuario;
        private Label lblTitulo;
        private Panel pnlFormulario;
        private Button btnAgregar;
        private TextBox textDescripcion;
        private Label lblDescripcion;
        private ComboBox cmbTipo;
        private Label lblTipo;
        private TextBox textNombre;
        private Label lblNombre;
        private Label lblNuevaTransaccion;
        private NumericUpDown nudMonto;
        private Label lblMonto;
        private ComboBox cmbCatrgoria;
        private Label lblCategoria;
        private ComboBox cmbEstado;
        private Label lblEstado;
        private Label lblFecha;
        private ComboBox cmbCuenta;
        private Label lblCuenta;
        private DateTimePicker dtpFecha;
        private DataGridView dgvTransacciones;
        private DataGridViewTextBoxColumn colFecha;
        private DataGridViewTextBoxColumn colNombre;
        private DataGridViewTextBoxColumn colTipo;
        private DataGridViewTextBoxColumn colMonto;
        private DataGridViewTextBoxColumn colCuenta;
        private DataGridViewTextBoxColumn colEstado;
        private DataGridViewButtonColumn colEditar;
        private DataGridViewButtonColumn colEliminar;
    }
}


