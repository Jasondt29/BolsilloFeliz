using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinFormsClient.Forms
{
    partial class FrmEntidades
    {
        private System.ComponentModel.IContainer components = null;

        private Panel pnlMenu;
        private Panel pnlSuperior;
        private Panel pnlContenido;
        private Panel pnlFormulario;

        private PictureBox picLogo;

        private Label lblTitulo;
        private Label lblUsuario;
        private Label lblNuevaEntidad;

        private Label lblNombre;
        private Label lblIdentificacion;
        private Label lblEmail;
        private Label lblTipo;
        private Label lblTelefono;
        private Label lblDireccion;

        private TextBox txtNombre;
        private TextBox txtIdentificacion;
        private TextBox txtEmail;
        private TextBox txtTelefono;
        private TextBox txtDireccion;

        private ComboBox cmbTipo;

        private Button btnAgregar;
        private Button btnCerrarSesion;

        private Button btnDashboard;
        private Button btnCuentas;
        private Button btnTransacciones;
        private Button btnCategorias;
        private Button btnPresupuestos;
        private Button btnAhorros;
        private Button btnAlertas;
        private Button btnEntidades;
        private Button btnMonedas;

        private DataGridView dgvEntidades;

        private DataGridViewTextBoxColumn colNombre;
        private DataGridViewTextBoxColumn colTipo;
        private DataGridViewTextBoxColumn colIdentificacion;
        private DataGridViewTextBoxColumn colTelefono;
        private DataGridViewTextBoxColumn colEmail;
        private DataGridViewTextBoxColumn colDireccion;

        private DataGridViewButtonColumn colEditar;
        private DataGridViewButtonColumn colEliminar;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmEntidades));
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            pnlMenu = new Panel();
            picLogo = new PictureBox();
            btnDashboard = new Button();
            btnCuentas = new Button();
            btnTransacciones = new Button();
            btnCategorias = new Button();
            btnPresupuestos = new Button();
            btnAhorros = new Button();
            btnAlertas = new Button();
            btnEntidades = new Button();
            btnMonedas = new Button();
            pnlSuperior = new Panel();
            lblTitulo = new Label();
            lblUsuario = new Label();
            btnCerrarSesion = new Button();
            pnlContenido = new Panel();
            pnlFormulario = new Panel();
            lblNuevaEntidad = new Label();
            lblNombre = new Label();
            txtNombre = new TextBox();
            lblIdentificacion = new Label();
            txtIdentificacion = new TextBox();
            lblEmail = new Label();
            txtEmail = new TextBox();
            lblTipo = new Label();
            cmbTipo = new ComboBox();
            lblTelefono = new Label();
            txtTelefono = new TextBox();
            lblDireccion = new Label();
            txtDireccion = new TextBox();
            btnAgregar = new Button();
            dgvEntidades = new DataGridView();
            colEditar = new DataGridViewButtonColumn();
            colEliminar = new DataGridViewButtonColumn();
            pnlMenu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            pnlSuperior.SuspendLayout();
            pnlContenido.SuspendLayout();
            pnlFormulario.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvEntidades).BeginInit();
            SuspendLayout();
            // 
            // pnlMenu
            // 
            pnlMenu.AutoScroll = true;
            pnlMenu.BackColor = Color.FromArgb(8, 69, 42);
            pnlMenu.Controls.Add(picLogo);
            pnlMenu.Controls.Add(btnDashboard);
            pnlMenu.Controls.Add(btnCuentas);
            pnlMenu.Controls.Add(btnTransacciones);
            pnlMenu.Controls.Add(btnCategorias);
            pnlMenu.Controls.Add(btnPresupuestos);
            pnlMenu.Controls.Add(btnAhorros);
            pnlMenu.Controls.Add(btnAlertas);
            pnlMenu.Controls.Add(btnEntidades);
            pnlMenu.Controls.Add(btnMonedas);
            pnlMenu.Dock = DockStyle.Left;
            pnlMenu.Location = new Point(0, 0);
            pnlMenu.Margin = new Padding(3, 4, 3, 4);
            pnlMenu.Name = "pnlMenu";
            pnlMenu.Size = new Size(229, 800);
            pnlMenu.TabIndex = 1;
            // 
            // picLogo
            // 
            picLogo.BackColor = Color.Transparent;
            picLogo.Image = (Image)resources.GetObject("picLogo.Image");
            picLogo.Location = new Point(17, 13);
            picLogo.Margin = new Padding(3, 4, 3, 4);
            picLogo.Name = "picLogo";
            picLogo.Size = new Size(194, 113);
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
            btnDashboard.ForeColor = Color.White;
            btnDashboard.Location = new Point(11, 140);
            btnDashboard.Margin = new Padding(3, 4, 3, 4);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Padding = new Padding(11, 0, 0, 0);
            btnDashboard.Size = new Size(206, 48);
            btnDashboard.TabIndex = 1;
            btnDashboard.Text = "⌂    Inicio";
            btnDashboard.TextAlign = ContentAlignment.MiddleLeft;
            btnDashboard.UseVisualStyleBackColor = false;
            // 
            // btnCuentas
            // 
            btnCuentas.BackColor = Color.FromArgb(8, 69, 42);
            btnCuentas.Cursor = Cursors.Hand;
            btnCuentas.FlatAppearance.BorderSize = 0;
            btnCuentas.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 107, 40);
            btnCuentas.FlatStyle = FlatStyle.Flat;
            btnCuentas.ForeColor = Color.White;
            btnCuentas.Location = new Point(11, 193);
            btnCuentas.Margin = new Padding(3, 4, 3, 4);
            btnCuentas.Name = "btnCuentas";
            btnCuentas.Padding = new Padding(11, 0, 0, 0);
            btnCuentas.Size = new Size(206, 48);
            btnCuentas.TabIndex = 2;
            btnCuentas.Text = "▣    Cuentas";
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
            btnTransacciones.ForeColor = Color.White;
            btnTransacciones.Location = new Point(11, 247);
            btnTransacciones.Margin = new Padding(3, 4, 3, 4);
            btnTransacciones.Name = "btnTransacciones";
            btnTransacciones.Padding = new Padding(11, 0, 0, 0);
            btnTransacciones.Size = new Size(206, 48);
            btnTransacciones.TabIndex = 3;
            btnTransacciones.Text = "⇄    Transacciones";
            btnTransacciones.TextAlign = ContentAlignment.MiddleLeft;
            btnTransacciones.UseVisualStyleBackColor = false;
            // 
            // btnCategorias
            // 
            btnCategorias.BackColor = Color.FromArgb(8, 69, 42);
            btnCategorias.Cursor = Cursors.Hand;
            btnCategorias.FlatAppearance.BorderSize = 0;
            btnCategorias.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 107, 40);
            btnCategorias.FlatStyle = FlatStyle.Flat;
            btnCategorias.ForeColor = Color.White;
            btnCategorias.Location = new Point(11, 300);
            btnCategorias.Margin = new Padding(3, 4, 3, 4);
            btnCategorias.Name = "btnCategorias";
            btnCategorias.Padding = new Padding(11, 0, 0, 0);
            btnCategorias.Size = new Size(206, 48);
            btnCategorias.TabIndex = 4;
            btnCategorias.Text = "▦    Categorías";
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
            btnPresupuestos.ForeColor = Color.White;
            btnPresupuestos.Location = new Point(11, 353);
            btnPresupuestos.Margin = new Padding(3, 4, 3, 4);
            btnPresupuestos.Name = "btnPresupuestos";
            btnPresupuestos.Padding = new Padding(11, 0, 0, 0);
            btnPresupuestos.Size = new Size(206, 48);
            btnPresupuestos.TabIndex = 5;
            btnPresupuestos.Text = "▤    Presupuestos";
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
            btnAhorros.ForeColor = Color.White;
            btnAhorros.Location = new Point(11, 407);
            btnAhorros.Margin = new Padding(3, 4, 3, 4);
            btnAhorros.Name = "btnAhorros";
            btnAhorros.Padding = new Padding(11, 0, 0, 0);
            btnAhorros.Size = new Size(206, 48);
            btnAhorros.TabIndex = 6;
            btnAhorros.Text = "$    Ahorros";
            btnAhorros.TextAlign = ContentAlignment.MiddleLeft;
            btnAhorros.UseVisualStyleBackColor = false;
            // 
            // btnAlertas
            // 
            btnAlertas.BackColor = Color.FromArgb(8, 69, 42);
            btnAlertas.Cursor = Cursors.Hand;
            btnAlertas.FlatAppearance.BorderSize = 0;
            btnAlertas.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 107, 40);
            btnAlertas.FlatStyle = FlatStyle.Flat;
            btnAlertas.ForeColor = Color.White;
            btnAlertas.Location = new Point(0, 0);
            btnAlertas.Margin = new Padding(3, 4, 3, 4);
            btnAlertas.Name = "btnAlertas";
            btnAlertas.Padding = new Padding(11, 0, 0, 0);
            btnAlertas.Size = new Size(206, 48);
            btnAlertas.TabIndex = 7;
            btnAlertas.Text = "♧    Alertas";
            btnAlertas.TextAlign = ContentAlignment.MiddleLeft;
            btnAlertas.UseVisualStyleBackColor = false;
          //  btnAlertas.Click += btnAlertas_Click;
            // 
            // btnEntidades
            // 
            btnEntidades.BackColor = Color.FromArgb(0, 136, 63);
            btnEntidades.Cursor = Cursors.Hand;
            btnEntidades.FlatAppearance.BorderSize = 0;
            btnEntidades.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 150, 65);
            btnEntidades.FlatStyle = FlatStyle.Flat;
            btnEntidades.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnEntidades.ForeColor = Color.White;
            btnEntidades.Location = new Point(11, 460);
            btnEntidades.Margin = new Padding(3, 4, 3, 4);
            btnEntidades.Name = "btnEntidades";
            btnEntidades.Padding = new Padding(11, 0, 0, 0);
            btnEntidades.Size = new Size(206, 48);
            btnEntidades.TabIndex = 8;
            btnEntidades.Text = "▣    Entidades";
            btnEntidades.TextAlign = ContentAlignment.MiddleLeft;
            btnEntidades.UseVisualStyleBackColor = false;
            // 
            // pnlSuperior
            // 
            pnlSuperior.BackColor = Color.FromArgb(7, 59, 36);
            pnlSuperior.Controls.Add(lblTitulo);
            pnlSuperior.Controls.Add(lblUsuario);
            pnlSuperior.Controls.Add(btnCerrarSesion);
            pnlSuperior.Dock = DockStyle.Top;
            pnlSuperior.Location = new Point(0, 0);
            pnlSuperior.Margin = new Padding(3, 4, 3, 4);
            pnlSuperior.Name = "pnlSuperior";
            pnlSuperior.Size = new Size(1261, 67);
            pnlSuperior.TabIndex = 2;
            // 
            // lblTitulo
            // 
            lblTitulo.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(23, 11);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(343, 45);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Entidades";
            // 
            // lblUsuario
            // 
            lblUsuario.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblUsuario.Font = new Font("Segoe UI", 10F);
            lblUsuario.ForeColor = Color.White;
            lblUsuario.Location = new Point(826, 13);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(251, 40);
            lblUsuario.TabIndex = 1;
            lblUsuario.Text = "Hola, Juan Pérez";
            lblUsuario.TextAlign = ContentAlignment.MiddleRight;
            // 
            // btnCerrarSesion
            // 
            btnCerrarSesion.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCerrarSesion.BackColor = Color.FromArgb(181, 42, 54);
            btnCerrarSesion.Cursor = Cursors.Hand;
            btnCerrarSesion.FlatAppearance.BorderSize = 0;
            btnCerrarSesion.FlatAppearance.MouseOverBackColor = Color.FromArgb(210, 45, 55);
            btnCerrarSesion.FlatStyle = FlatStyle.Flat;
            btnCerrarSesion.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCerrarSesion.ForeColor = Color.White;
            btnCerrarSesion.Location = new Point(1095, 11);
            btnCerrarSesion.Margin = new Padding(3, 4, 3, 4);
            btnCerrarSesion.Name = "btnCerrarSesion";
            btnCerrarSesion.Size = new Size(149, 45);
            btnCerrarSesion.TabIndex = 2;
            btnCerrarSesion.Text = "Cerrar sesión";
            btnCerrarSesion.UseVisualStyleBackColor = false;
           
            // 
            // pnlContenido
            // 
            pnlContenido.BackColor = Color.FromArgb(226, 245, 235);
            pnlContenido.Controls.Add(pnlFormulario);
            pnlContenido.Controls.Add(dgvEntidades);
            pnlContenido.Controls.Add(pnlSuperior);
            pnlContenido.Dock = DockStyle.Fill;
            pnlContenido.Location = new Point(229, 0);
            pnlContenido.Margin = new Padding(3, 4, 3, 4);
            pnlContenido.Name = "pnlContenido";
            pnlContenido.Size = new Size(1261, 800);
            pnlContenido.TabIndex = 0;
            // 
            // pnlFormulario
            // 
            pnlFormulario.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlFormulario.BackColor = Color.FromArgb(226, 245, 235);
            pnlFormulario.Controls.Add(lblNuevaEntidad);
            pnlFormulario.Controls.Add(lblNombre);
            pnlFormulario.Controls.Add(txtNombre);
            pnlFormulario.Controls.Add(lblIdentificacion);
            pnlFormulario.Controls.Add(txtIdentificacion);
            pnlFormulario.Controls.Add(lblEmail);
            pnlFormulario.Controls.Add(txtEmail);
            pnlFormulario.Controls.Add(lblTipo);
            pnlFormulario.Controls.Add(cmbTipo);
            pnlFormulario.Controls.Add(lblTelefono);
            pnlFormulario.Controls.Add(txtTelefono);
            pnlFormulario.Controls.Add(lblDireccion);
            pnlFormulario.Controls.Add(txtDireccion);
            pnlFormulario.Controls.Add(btnAgregar);
            pnlFormulario.Location = new Point(23, 87);
            pnlFormulario.Margin = new Padding(3, 4, 3, 4);
            pnlFormulario.Name = "pnlFormulario";
            pnlFormulario.Size = new Size(2244, 273);
            pnlFormulario.TabIndex = 0;
            // 
            // lblNuevaEntidad
            // 
            lblNuevaEntidad.AutoSize = true;
            lblNuevaEntidad.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblNuevaEntidad.ForeColor = Color.FromArgb(8, 22, 63);
            lblNuevaEntidad.Location = new Point(17, 7);
            lblNuevaEntidad.Name = "lblNuevaEntidad";
            lblNuevaEntidad.Size = new Size(151, 28);
            lblNuevaEntidad.TabIndex = 0;
            lblNuevaEntidad.Text = "Nueva entidad";
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(17, 56);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(67, 20);
            lblNombre.TabIndex = 1;
            lblNombre.Text = "Nombre:";
            // 
            // txtNombre
            // 
            txtNombre.BackColor = Color.White;
            txtNombre.BorderStyle = BorderStyle.FixedSingle;
            txtNombre.Font = new Font("Segoe UI", 11F);
            txtNombre.Location = new Point(171, 49);
            txtNombre.Margin = new Padding(3, 4, 3, 4);
            txtNombre.Name = "txtNombre";
            txtNombre.PlaceholderText = "Nombre de la entidad";
            txtNombre.Size = new Size(400, 32);
            txtNombre.TabIndex = 0;
            // 
            // lblIdentificacion
            // 
            lblIdentificacion.AutoSize = true;
            lblIdentificacion.Location = new Point(17, 109);
            lblIdentificacion.Name = "lblIdentificacion";
            lblIdentificacion.Size = new Size(102, 20);
            lblIdentificacion.TabIndex = 2;
            lblIdentificacion.Text = "Identificación:";
            // 
            // txtIdentificacion
            // 
            txtIdentificacion.BackColor = Color.White;
            txtIdentificacion.BorderStyle = BorderStyle.FixedSingle;
            txtIdentificacion.Font = new Font("Segoe UI", 11F);
            txtIdentificacion.Location = new Point(171, 103);
            txtIdentificacion.Margin = new Padding(3, 4, 3, 4);
            txtIdentificacion.Name = "txtIdentificacion";
            txtIdentificacion.PlaceholderText = "RNC o identificación";
            txtIdentificacion.Size = new Size(400, 32);
            txtIdentificacion.TabIndex = 2;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(17, 163);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(49, 20);
            lblEmail.TabIndex = 3;
            lblEmail.Text = "Email:";
            // 
            // txtEmail
            // 
            txtEmail.BackColor = Color.White;
            txtEmail.BorderStyle = BorderStyle.FixedSingle;
            txtEmail.Font = new Font("Segoe UI", 11F);
            txtEmail.Location = new Point(171, 156);
            txtEmail.Margin = new Padding(3, 4, 3, 4);
            txtEmail.Name = "txtEmail";
            txtEmail.PlaceholderText = "Correo electrónico";
            txtEmail.Size = new Size(400, 32);
            txtEmail.TabIndex = 4;
            // 
            // lblTipo
            // 
            lblTipo.AutoSize = true;
            lblTipo.Location = new Point(629, 56);
            lblTipo.Name = "lblTipo";
            lblTipo.Size = new Size(42, 20);
            lblTipo.TabIndex = 5;
            lblTipo.Text = "Tipo:";
            // 
            // cmbTipo
            // 
            cmbTipo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cmbTipo.BackColor = Color.White;
            cmbTipo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTipo.Font = new Font("Segoe UI", 11F);
            cmbTipo.FormattingEnabled = true;
            cmbTipo.Items.AddRange(new object[] { "Banco", "Cooperativa", "Comercio", "Telecomunicaciones", "Servicios", "Institución financiera", "Otro" });
            cmbTipo.Location = new Point(766, 49);
            cmbTipo.Margin = new Padding(3, 4, 3, 4);
            cmbTipo.Name = "cmbTipo";
            cmbTipo.Size = new Size(1460, 33);
            cmbTipo.TabIndex = 1;
            // 
            // lblTelefono
            // 
            lblTelefono.AutoSize = true;
            lblTelefono.Location = new Point(629, 109);
            lblTelefono.Name = "lblTelefono";
            lblTelefono.Size = new Size(70, 20);
            lblTelefono.TabIndex = 6;
            lblTelefono.Text = "Teléfono:";
            // 
            // txtTelefono
            // 
            txtTelefono.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtTelefono.BackColor = Color.White;
            txtTelefono.BorderStyle = BorderStyle.FixedSingle;
            txtTelefono.Font = new Font("Segoe UI", 11F);
            txtTelefono.Location = new Point(766, 103);
            txtTelefono.Margin = new Padding(3, 4, 3, 4);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.PlaceholderText = "(809) 000-0000";
            txtTelefono.Size = new Size(1460, 32);
            txtTelefono.TabIndex = 3;
            // 
            // lblDireccion
            // 
            lblDireccion.AutoSize = true;
            lblDireccion.Location = new Point(629, 163);
            lblDireccion.Name = "lblDireccion";
            lblDireccion.Size = new Size(75, 20);
            lblDireccion.TabIndex = 7;
            lblDireccion.Text = "Dirección:";
            // 
            // txtDireccion
            // 
            txtDireccion.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtDireccion.BackColor = Color.White;
            txtDireccion.BorderStyle = BorderStyle.FixedSingle;
            txtDireccion.Font = new Font("Segoe UI", 11F);
            txtDireccion.Location = new Point(766, 156);
            txtDireccion.Margin = new Padding(3, 4, 3, 4);
            txtDireccion.Name = "txtDireccion";
            txtDireccion.PlaceholderText = "Dirección de la entidad";
            txtDireccion.Size = new Size(1460, 32);
            txtDireccion.TabIndex = 5;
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
            btnAgregar.Location = new Point(417, 213);
            btnAgregar.Margin = new Padding(3, 4, 3, 4);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(229, 48);
            btnAgregar.TabIndex = 6;
            btnAgregar.Text = "+   Agregar entidad";
            btnAgregar.UseVisualStyleBackColor = false;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // dgvEntidades
            // 
            dgvEntidades.AllowUserToAddRows = false;
            dgvEntidades.AllowUserToDeleteRows = false;
            dgvEntidades.AllowUserToResizeRows = false;
            dgvEntidades.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvEntidades.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvEntidades.BackgroundColor = Color.White;
            dgvEntidades.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvEntidades.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dgvEntidades.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvEntidades.ColumnHeadersHeight = 36;
            dgvEntidades.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvEntidades.Columns.AddRange(new DataGridViewColumn[] { colEditar, colEliminar });
            dgvEntidades.EnableHeadersVisualStyles = false;
            dgvEntidades.GridColor = Color.FromArgb(215, 225, 220);
            dgvEntidades.Location = new Point(23, 380);
            dgvEntidades.Margin = new Padding(3, 4, 3, 4);
            dgvEntidades.MultiSelect = false;
            dgvEntidades.Name = "dgvEntidades";
            dgvEntidades.ReadOnly = true;
            dgvEntidades.RowHeadersVisible = false;
            dgvEntidades.RowHeadersWidth = 51;
            dgvEntidades.RowTemplate.Height = 38;
            dgvEntidades.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEntidades.Size = new Size(2244, 1053);
            dgvEntidades.TabIndex = 1;
            dgvEntidades.CellContentClick += dgvEntidades_CellContentClick;
            dgvEntidades.CellPainting += dgvEntidades_CellPainting;
            // 
            // colEditar
            // 
            colEditar.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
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
            // FrmEntidades
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(226, 245, 235);
            ClientSize = new Size(1490, 800);
            Controls.Add(pnlContenido);
            Controls.Add(pnlMenu);
            Font = new Font("Segoe UI", 9F);
            ForeColor = Color.FromArgb(8, 22, 63);
            Margin = new Padding(3, 4, 3, 4);
            MinimumSize = new Size(1506, 784);
            Name = "FrmEntidades";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "BolsilloFeliz - Entidades";
            pnlMenu.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            pnlSuperior.ResumeLayout(false);
            pnlContenido.ResumeLayout(false);
            pnlFormulario.ResumeLayout(false);
            pnlFormulario.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvEntidades).EndInit();
            ResumeLayout(false);
        }
    }
}