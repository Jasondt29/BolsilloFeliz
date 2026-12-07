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
        private System.ComponentModel.IContainer? components = null;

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

            pnlMenu = new Panel();
            picLogo = new PictureBox();
            btnInicio = new Button();
            btnCuentas = new Button();
            btnTransacciones = new Button();
            btnTransferencias = new Button();
            btnCategorias = new Button();
            btnPresupuestos = new Button();
            btnAhorros = new Button();
            btnDeudas = new Button();
            btnPrestamos = new Button();
            btnEntidades = new Button();

            pnlContenido = new Panel();
            pnlSuperior = new Panel();
            lblTitulo = new Label();
            lblUsuario = new Label();
            btnCerrarSesion = new Button();

            pnlFormulario = new Panel();
            lblNuevaEntidad = new Label();
            lblNombre = new Label();
            txtNombre = new TextBox();
            lblTipo = new Label();
            cmbTipo = new ComboBox();
            lblIdentificacion = new Label();
            txtIdentificacion = new TextBox();
            lblTelefono = new Label();
            txtTelefono = new TextBox();
            lblEmail = new Label();
            txtEmail = new TextBox();
            lblDireccion = new Label();
            txtDireccion = new TextBox();
            btnAgregar = new Button();
            btnLimpiar = new Button();

            dgvEntidades = new DataGridView();
            colEditar = new DataGridViewButtonColumn();
            colEliminar = new DataGridViewButtonColumn();

            pnlMenu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            pnlContenido.SuspendLayout();
            pnlSuperior.SuspendLayout();
            pnlFormulario.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvEntidades).BeginInit();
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
            pnlMenu.Size = new Size(200, 650);
            pnlMenu.TabIndex = 0;

            picLogo.BackColor = Color.Transparent;
            picLogo.Image = Properties.Resources.Logo;
            picLogo.Location = new Point(15, 12);
            picLogo.Name = "picLogo";
            picLogo.Size = new Size(170, 85);
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picLogo.TabIndex = 0;
            picLogo.TabStop = false;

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

            btnEntidades.BackColor = Color.FromArgb(0, 136, 63);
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
            // pnlContenido
            // 
            pnlContenido.BackColor = Color.FromArgb(226, 245, 235);
            pnlContenido.Controls.Add(dgvEntidades);
            pnlContenido.Controls.Add(pnlFormulario);
            pnlContenido.Controls.Add(pnlSuperior);
            pnlContenido.Dock = DockStyle.Fill;
            pnlContenido.Location = new Point(200, 0);
            pnlContenido.Name = "pnlContenido";
            pnlContenido.Size = new Size(1104, 650);
            pnlContenido.TabIndex = 1;

            // 
            // pnlSuperior
            // 
            pnlSuperior.BackColor = Color.FromArgb(7, 59, 36);
            pnlSuperior.Controls.Add(lblTitulo);
            pnlSuperior.Controls.Add(lblUsuario);
            pnlSuperior.Controls.Add(btnCerrarSesion);
            pnlSuperior.Dock = DockStyle.Top;
            pnlSuperior.Location = new Point(0, 0);
            pnlSuperior.Name = "pnlSuperior";
            pnlSuperior.Size = new Size(1104, 52);
            pnlSuperior.TabIndex = 0;

            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(20, 8);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Text = "Entidades";

            lblUsuario.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblUsuario.Font = new Font("Segoe UI", 10.5F);
            lblUsuario.ForeColor = Color.White;
            lblUsuario.Location = new Point(660, 15);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(280, 22);
            lblUsuario.Text = "Hola, Usuario";
            lblUsuario.TextAlign = ContentAlignment.MiddleRight;

            btnCerrarSesion.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCerrarSesion.BackColor = Color.FromArgb(181, 42, 54);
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
            pnlFormulario.Controls.Add(lblNuevaEntidad);
            pnlFormulario.Controls.Add(lblNombre);
            pnlFormulario.Controls.Add(txtNombre);
            pnlFormulario.Controls.Add(lblTipo);
            pnlFormulario.Controls.Add(cmbTipo);
            pnlFormulario.Controls.Add(lblIdentificacion);
            pnlFormulario.Controls.Add(txtIdentificacion);
            pnlFormulario.Controls.Add(lblTelefono);
            pnlFormulario.Controls.Add(txtTelefono);
            pnlFormulario.Controls.Add(lblEmail);
            pnlFormulario.Controls.Add(txtEmail);
            pnlFormulario.Controls.Add(lblDireccion);
            pnlFormulario.Controls.Add(txtDireccion);
            pnlFormulario.Controls.Add(btnAgregar);
            pnlFormulario.Controls.Add(btnLimpiar);
            pnlFormulario.Location = new Point(20, 62);
            pnlFormulario.Name = "pnlFormulario";
            pnlFormulario.Size = new Size(1064, 215);
            pnlFormulario.TabIndex = 1;

            lblNuevaEntidad.AutoSize = true;
            lblNuevaEntidad.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
            lblNuevaEntidad.ForeColor = Color.FromArgb(8, 22, 63);
            lblNuevaEntidad.Location = new Point(15, 5);
            lblNuevaEntidad.Name = "lblNuevaEntidad";
            lblNuevaEntidad.Text = "Nueva entidad";

            lblNombre.AutoSize = true;
            lblNombre.Font = new Font("Segoe UI", 10F);
            lblNombre.Location = new Point(15, 42);
            lblNombre.Name = "lblNombre";
            lblNombre.Text = "Nombre:";

            txtNombre.BackColor = Color.White;
            txtNombre.Font = new Font("Segoe UI", 11F);
            txtNombre.Location = new Point(150, 37);
            txtNombre.Name = "txtNombre";
            txtNombre.PlaceholderText = "Nombre de la entidad";
            txtNombre.Size = new Size(350, 27);
            txtNombre.TabIndex = 1;

            lblTipo.AutoSize = true;
            lblTipo.Font = new Font("Segoe UI", 10F);
            lblTipo.Location = new Point(550, 42);
            lblTipo.Name = "lblTipo";
            lblTipo.Text = "Tipo:";

            cmbTipo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cmbTipo.BackColor = Color.White;
            cmbTipo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTipo.Font = new Font("Segoe UI", 11F);
            cmbTipo.Items.AddRange(new object[] { "Banco", "Cooperativa", "Comercio", "Telecomunicaciones", "Servicios", "Institución financiera", "Otro" });
            cmbTipo.Location = new Point(670, 37);
            cmbTipo.Name = "cmbTipo";
            cmbTipo.Size = new Size(375, 28);
            cmbTipo.TabIndex = 2;

            lblIdentificacion.AutoSize = true;
            lblIdentificacion.Font = new Font("Segoe UI", 10F);
            lblIdentificacion.Location = new Point(15, 80);
            lblIdentificacion.Name = "lblIdentificacion";
            lblIdentificacion.Text = "Identificación:";

            txtIdentificacion.BackColor = Color.White;
            txtIdentificacion.Font = new Font("Segoe UI", 11F);
            txtIdentificacion.Location = new Point(150, 75);
            txtIdentificacion.Name = "txtIdentificacion";
            txtIdentificacion.PlaceholderText = "RNC o Cédula";
            txtIdentificacion.Size = new Size(350, 27);
            txtIdentificacion.TabIndex = 3;

            lblTelefono.AutoSize = true;
            lblTelefono.Font = new Font("Segoe UI", 10F);
            lblTelefono.Location = new Point(550, 80);
            lblTelefono.Name = "lblTelefono";
            lblTelefono.Text = "Teléfono:";

            txtTelefono.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtTelefono.BackColor = Color.White;
            txtTelefono.Font = new Font("Segoe UI", 11F);
            txtTelefono.Location = new Point(670, 75);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.PlaceholderText = "(809) 000-0000";
            txtTelefono.Size = new Size(375, 27);
            txtTelefono.TabIndex = 4;

            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI", 10F);
            lblEmail.Location = new Point(15, 118);
            lblEmail.Name = "lblEmail";
            lblEmail.Text = "Correo:";

            txtEmail.BackColor = Color.White;
            txtEmail.Font = new Font("Segoe UI", 11F);
            txtEmail.Location = new Point(150, 113);
            txtEmail.Name = "txtEmail";
            txtEmail.PlaceholderText = "correo@entidad.com";
            txtEmail.Size = new Size(350, 27);
            txtEmail.TabIndex = 5;

            lblDireccion.AutoSize = true;
            lblDireccion.Font = new Font("Segoe UI", 10F);
            lblDireccion.Location = new Point(550, 118);
            lblDireccion.Name = "lblDireccion";
            lblDireccion.Text = "Dirección:";

            txtDireccion.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtDireccion.BackColor = Color.White;
            txtDireccion.Font = new Font("Segoe UI", 11F);
            txtDireccion.Location = new Point(670, 113);
            txtDireccion.Name = "txtDireccion";
            txtDireccion.PlaceholderText = "Dirección opcional";
            txtDireccion.Size = new Size(375, 27);
            txtDireccion.TabIndex = 6;

            btnAgregar.BackColor = Color.FromArgb(0, 107, 40);
            btnAgregar.Cursor = Cursors.Hand;
            btnAgregar.FlatAppearance.BorderSize = 0;
            btnAgregar.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 130, 50);
            btnAgregar.FlatStyle = FlatStyle.Flat;
            btnAgregar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnAgregar.ForeColor = Color.White;
            btnAgregar.Location = new Point(365, 162);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(200, 36);
            btnAgregar.TabIndex = 7;
            btnAgregar.Text = "+   Agregar entidad";
            btnAgregar.UseVisualStyleBackColor = false;

            btnLimpiar.BackColor = Color.White;
            btnLimpiar.Cursor = Cursors.Hand;
            btnLimpiar.FlatAppearance.MouseOverBackColor = Color.FromArgb(235, 242, 238);
            btnLimpiar.FlatStyle = FlatStyle.Flat;
            btnLimpiar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnLimpiar.ForeColor = Color.FromArgb(8, 22, 63);
            btnLimpiar.Location = new Point(580, 162);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(125, 36);
            btnLimpiar.TabIndex = 8;
            btnLimpiar.Text = "↻   Limpiar";
            btnLimpiar.UseVisualStyleBackColor = false;

            // 
            // dgvEntidades
            // 
            dgvEntidades.AllowUserToAddRows = false;
            dgvEntidades.AllowUserToDeleteRows = false;
            dgvEntidades.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvEntidades.BackgroundColor = Color.White;
            dgvEntidades.BorderStyle = BorderStyle.FixedSingle;
            dgvEntidades.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            headerStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            headerStyle.BackColor = Color.FromArgb(240, 244, 242);
            headerStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            headerStyle.ForeColor = Color.FromArgb(8, 22, 63);
            dgvEntidades.ColumnHeadersDefaultCellStyle = headerStyle;
            dgvEntidades.ColumnHeadersHeight = 38;
            dgvEntidades.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvEntidades.Columns.AddRange(new DataGridViewColumn[] { colEditar, colEliminar });
            rowStyle.Font = new Font("Segoe UI", 9.5F);
            rowStyle.ForeColor = Color.FromArgb(8, 22, 63);
            rowStyle.SelectionBackColor = Color.FromArgb(215, 240, 225);
            rowStyle.SelectionForeColor = Color.FromArgb(8, 22, 63);
            dgvEntidades.DefaultCellStyle = rowStyle;
            dgvEntidades.EnableHeadersVisualStyles = false;
            dgvEntidades.GridColor = Color.FromArgb(215, 225, 220);
            dgvEntidades.Location = new Point(20, 285);
            dgvEntidades.MultiSelect = false;
            dgvEntidades.Name = "dgvEntidades";
            dgvEntidades.ReadOnly = true;
            dgvEntidades.RowHeadersVisible = false;
            dgvEntidades.RowTemplate.Height = 38;
            dgvEntidades.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEntidades.Size = new Size(1064, 345);
            dgvEntidades.TabIndex = 2;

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
            // FrmEntidades
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(226, 245, 235);
            ClientSize = new Size(1304, 650);
            Controls.Add(pnlContenido);
            Controls.Add(pnlMenu);
            Font = new Font("Segoe UI", 9F);
            ForeColor = Color.FromArgb(8, 22, 63);
            MinimumSize = new Size(1320, 650);
            Name = "FrmEntidades";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "BolsilloFeliz - Entidades";

            pnlMenu.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            pnlContenido.ResumeLayout(false);
            pnlSuperior.ResumeLayout(false);
            pnlSuperior.PerformLayout();
            pnlFormulario.ResumeLayout(false);
            pnlFormulario.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvEntidades).EndInit();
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
        private Label lblNuevaEntidad;
        private Label lblNombre;
        private TextBox txtNombre;
        private Label lblTipo;
        private ComboBox cmbTipo;
        private Label lblIdentificacion;
        private TextBox txtIdentificacion;
        private Label lblTelefono;
        private TextBox txtTelefono;
        private Label lblEmail;
        private TextBox txtEmail;
        private Label lblDireccion;
        private TextBox txtDireccion;
        private Button btnAgregar;
        private Button btnLimpiar;

        private DataGridView dgvEntidades;
        private DataGridViewTextBoxColumn? colNombre;
        private DataGridViewTextBoxColumn? colTipo;
        private DataGridViewTextBoxColumn? colIdentificacion;
        private DataGridViewTextBoxColumn? colTelefono;
        private DataGridViewTextBoxColumn? colEmail;
        private DataGridViewTextBoxColumn? colDireccion;
        private DataGridViewButtonColumn colEditar;
        private DataGridViewButtonColumn colEliminar;
    }
}