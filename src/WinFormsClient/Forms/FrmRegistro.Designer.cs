using System.Drawing;
using System.Windows.Forms;
using Font = System.Drawing.Font;

namespace WinFormsClient.Forms
{
    partial class FrmRegistro
    {
        private System.ComponentModel.IContainer components = null;

        private PictureBox picLogo;
        private Panel pnlRegistro;

        private Label lblTitulo;
        private Label lblNombres;
        private Label lblApellidos;
        private Label lblCorreo;
        private Label lblContrasena;
        private Label lblTieneCuenta;

        private Panel pnlNombres;
        private Panel pnlApellidos;
        private Panel pnlCorreo;
        private Panel pnlContrasena;

        private TextBox txtNombres;
        private TextBox txtApellidos;
        private TextBox txtCorreo;
        private TextBox txtContrasena;

        private PictureBox picNombres;
        private PictureBox picApellidos;
        private PictureBox picCorreo;
        private PictureBox picCandado;
        private PictureBox picMostrar;

        private Button btnRegistrarse;
        private LinkLabel lnkIniciarSesion;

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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmRegistro));
            picLogo = new PictureBox();
            pnlRegistro = new Panel();
            lblTitulo = new Label();
            lblNombres = new Label();
            pnlNombres = new Panel();
            picNombres = new PictureBox();
            txtNombres = new TextBox();
            lblApellidos = new Label();
            pnlApellidos = new Panel();
            picApellidos = new PictureBox();
            txtApellidos = new TextBox();
            lblCorreo = new Label();
            pnlCorreo = new Panel();
            picCorreo = new PictureBox();
            txtCorreo = new TextBox();
            lblContrasena = new Label();
            pnlContrasena = new Panel();
            picCandado = new PictureBox();
            txtContrasena = new TextBox();
            picMostrar = new PictureBox();
            btnRegistrarse = new Button();
            lblTieneCuenta = new Label();
            lnkIniciarSesion = new LinkLabel();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            pnlRegistro.SuspendLayout();
            pnlNombres.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picNombres).BeginInit();
            pnlApellidos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picApellidos).BeginInit();
            pnlCorreo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picCorreo).BeginInit();
            pnlContrasena.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picCandado).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picMostrar).BeginInit();
            SuspendLayout();
            // 
            // picLogo
            // 
            picLogo.BackColor = Color.Transparent;
            picLogo.Image = (Image)resources.GetObject("picLogo.Image");
            picLogo.Location = new Point(103, 27);
            picLogo.Margin = new Padding(3, 4, 3, 4);
            picLogo.Name = "picLogo";
            picLogo.Size = new Size(309, 113);
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picLogo.TabIndex = 0;
            picLogo.TabStop = false;
            // 
            // pnlRegistro
            // 
            pnlRegistro.BackColor = Color.FromArgb(241, 248, 244);
            pnlRegistro.BorderStyle = BorderStyle.FixedSingle;
            pnlRegistro.Controls.Add(lblTitulo);
            pnlRegistro.Controls.Add(lblNombres);
            pnlRegistro.Controls.Add(pnlNombres);
            pnlRegistro.Controls.Add(lblApellidos);
            pnlRegistro.Controls.Add(pnlApellidos);
            pnlRegistro.Controls.Add(lblCorreo);
            pnlRegistro.Controls.Add(pnlCorreo);
            pnlRegistro.Controls.Add(lblContrasena);
            pnlRegistro.Controls.Add(pnlContrasena);
            pnlRegistro.Controls.Add(btnRegistrarse);
            pnlRegistro.Controls.Add(lblTieneCuenta);
            pnlRegistro.Controls.Add(lnkIniciarSesion);
            pnlRegistro.Location = new Point(46, 160);
            pnlRegistro.Margin = new Padding(3, 4, 3, 4);
            pnlRegistro.Name = "pnlRegistro";
            pnlRegistro.Size = new Size(423, 567);
            pnlRegistro.TabIndex = 1;
            // 
            // lblTitulo
            // 
            lblTitulo.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.FromArgb(8, 22, 63);
            lblTitulo.Location = new Point(0, 13);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(423, 47);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Crear cuenta";
            lblTitulo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblNombres
            // 
            lblNombres.AutoSize = true;
            lblNombres.Font = new Font("Segoe UI", 10F);
            lblNombres.ForeColor = Color.FromArgb(8, 22, 63);
            lblNombres.Location = new Point(23, 73);
            lblNombres.Name = "lblNombres";
            lblNombres.Size = new Size(84, 23);
            lblNombres.TabIndex = 1;
            lblNombres.Text = "Nombres:";
            // 
            // pnlNombres
            // 
            pnlNombres.BackColor = Color.White;
            pnlNombres.BorderStyle = BorderStyle.FixedSingle;
            pnlNombres.Controls.Add(picNombres);
            pnlNombres.Controls.Add(txtNombres);
            pnlNombres.Location = new Point(23, 107);
            pnlNombres.Margin = new Padding(3, 4, 3, 4);
            pnlNombres.Name = "pnlNombres";
            pnlNombres.Size = new Size(377, 46);
            pnlNombres.TabIndex = 0;
            // 
            // picNombres
            // 
            picNombres.Image = (Image)resources.GetObject("picNombres.Image");
            picNombres.Location = new Point(9, 9);
            picNombres.Margin = new Padding(3, 4, 3, 4);
            picNombres.Name = "picNombres";
            picNombres.Size = new Size(23, 27);
            picNombres.SizeMode = PictureBoxSizeMode.Zoom;
            picNombres.TabIndex = 0;
            picNombres.TabStop = false;
            // 
            // txtNombres
            // 
            txtNombres.BackColor = Color.White;
            txtNombres.BorderStyle = BorderStyle.None;
            txtNombres.Font = new Font("Segoe UI", 11F);
            txtNombres.ForeColor = Color.FromArgb(8, 22, 63);
            txtNombres.Location = new Point(43, 9);
            txtNombres.Margin = new Padding(3, 4, 3, 4);
            txtNombres.Name = "txtNombres";
            txtNombres.PlaceholderText = "Nombres";
            txtNombres.Size = new Size(320, 25);
            txtNombres.TabIndex = 0;
            // 
            // lblApellidos
            // 
            lblApellidos.AutoSize = true;
            lblApellidos.Font = new Font("Segoe UI", 10F);
            lblApellidos.ForeColor = Color.FromArgb(8, 22, 63);
            lblApellidos.Location = new Point(23, 160);
            lblApellidos.Name = "lblApellidos";
            lblApellidos.Size = new Size(83, 23);
            lblApellidos.TabIndex = 2;
            lblApellidos.Text = "Apellidos:";
            // 
            // pnlApellidos
            // 
            pnlApellidos.BackColor = Color.White;
            pnlApellidos.BorderStyle = BorderStyle.FixedSingle;
            pnlApellidos.Controls.Add(picApellidos);
            pnlApellidos.Controls.Add(txtApellidos);
            pnlApellidos.Location = new Point(23, 193);
            pnlApellidos.Margin = new Padding(3, 4, 3, 4);
            pnlApellidos.Name = "pnlApellidos";
            pnlApellidos.Size = new Size(377, 46);
            pnlApellidos.TabIndex = 1;
            // 
            // picApellidos
            // 
            picApellidos.Image = (Image)resources.GetObject("picApellidos.Image");
            picApellidos.Location = new Point(9, 9);
            picApellidos.Margin = new Padding(3, 4, 3, 4);
            picApellidos.Name = "picApellidos";
            picApellidos.Size = new Size(23, 27);
            picApellidos.SizeMode = PictureBoxSizeMode.Zoom;
            picApellidos.TabIndex = 0;
            picApellidos.TabStop = false;
            // 
            // txtApellidos
            // 
            txtApellidos.BackColor = Color.White;
            txtApellidos.BorderStyle = BorderStyle.None;
            txtApellidos.Font = new Font("Segoe UI", 11F);
            txtApellidos.ForeColor = Color.FromArgb(8, 22, 63);
            txtApellidos.Location = new Point(43, 9);
            txtApellidos.Margin = new Padding(3, 4, 3, 4);
            txtApellidos.Name = "txtApellidos";
            txtApellidos.PlaceholderText = "Apellidos";
            txtApellidos.Size = new Size(320, 25);
            txtApellidos.TabIndex = 0;
            // 
            // lblCorreo
            // 
            lblCorreo.AutoSize = true;
            lblCorreo.Font = new Font("Segoe UI", 10F);
            lblCorreo.ForeColor = Color.FromArgb(8, 22, 63);
            lblCorreo.Location = new Point(23, 247);
            lblCorreo.Name = "lblCorreo";
            lblCorreo.Size = new Size(155, 23);
            lblCorreo.TabIndex = 3;
            lblCorreo.Text = "Correo electrónico:";
            // 
            // pnlCorreo
            // 
            pnlCorreo.BackColor = Color.White;
            pnlCorreo.BorderStyle = BorderStyle.FixedSingle;
            pnlCorreo.Controls.Add(picCorreo);
            pnlCorreo.Controls.Add(txtCorreo);
            pnlCorreo.Location = new Point(23, 280);
            pnlCorreo.Margin = new Padding(3, 4, 3, 4);
            pnlCorreo.Name = "pnlCorreo";
            pnlCorreo.Size = new Size(377, 46);
            pnlCorreo.TabIndex = 2;
            // 
            // picCorreo
            // 
            picCorreo.Image = (Image)resources.GetObject("picCorreo.Image");
            picCorreo.Location = new Point(4, 9);
            picCorreo.Margin = new Padding(3, 4, 3, 4);
            picCorreo.Name = "picCorreo";
            picCorreo.Size = new Size(33, 27);
            picCorreo.SizeMode = PictureBoxSizeMode.Zoom;
            picCorreo.TabIndex = 0;
            picCorreo.TabStop = false;
            // 
            // txtCorreo
            // 
            txtCorreo.BackColor = Color.White;
            txtCorreo.BorderStyle = BorderStyle.None;
            txtCorreo.Font = new Font("Segoe UI", 11F);
            txtCorreo.ForeColor = Color.FromArgb(8, 22, 63);
            txtCorreo.Location = new Point(43, 9);
            txtCorreo.Margin = new Padding(3, 4, 3, 4);
            txtCorreo.Name = "txtCorreo";
            txtCorreo.PlaceholderText = "Correo electrónico";
            txtCorreo.Size = new Size(320, 25);
            txtCorreo.TabIndex = 0;
            // 
            // lblContrasena
            // 
            lblContrasena.AutoSize = true;
            lblContrasena.Font = new Font("Segoe UI", 10F);
            lblContrasena.ForeColor = Color.FromArgb(8, 22, 63);
            lblContrasena.Location = new Point(23, 333);
            lblContrasena.Name = "lblContrasena";
            lblContrasena.Size = new Size(101, 23);
            lblContrasena.TabIndex = 4;
            lblContrasena.Text = "Contraseña:";
            // 
            // pnlContrasena
            // 
            pnlContrasena.BackColor = Color.White;
            pnlContrasena.BorderStyle = BorderStyle.FixedSingle;
            pnlContrasena.Controls.Add(picCandado);
            pnlContrasena.Controls.Add(txtContrasena);
            pnlContrasena.Controls.Add(picMostrar);
            pnlContrasena.Location = new Point(23, 367);
            pnlContrasena.Margin = new Padding(3, 4, 3, 4);
            pnlContrasena.Name = "pnlContrasena";
            pnlContrasena.Size = new Size(377, 46);
            pnlContrasena.TabIndex = 3;
            // 
            // picCandado
            // 
            picCandado.Image = (Image)resources.GetObject("picCandado.Image");
            picCandado.Location = new Point(9, 9);
            picCandado.Margin = new Padding(3, 4, 3, 4);
            picCandado.Name = "picCandado";
            picCandado.Size = new Size(23, 27);
            picCandado.SizeMode = PictureBoxSizeMode.Zoom;
            picCandado.TabIndex = 0;
            picCandado.TabStop = false;
            // 
            // txtContrasena
            // 
            txtContrasena.BackColor = Color.White;
            txtContrasena.BorderStyle = BorderStyle.None;
            txtContrasena.Font = new Font("Segoe UI", 11F);
            txtContrasena.ForeColor = Color.FromArgb(8, 22, 63);
            txtContrasena.Location = new Point(43, 9);
            txtContrasena.Margin = new Padding(3, 4, 3, 4);
            txtContrasena.Name = "txtContrasena";
            txtContrasena.PlaceholderText = "Contraseña";
            txtContrasena.Size = new Size(286, 25);
            txtContrasena.TabIndex = 0;
            txtContrasena.UseSystemPasswordChar = true;
            // 
            // picMostrar
            // 
            picMostrar.Cursor = Cursors.Hand;
            picMostrar.Image = (Image)resources.GetObject("picMostrar.Image");
            picMostrar.InitialImage = (Image)resources.GetObject("picMostrar.InitialImage");
            picMostrar.Location = new Point(341, 9);
            picMostrar.Margin = new Padding(3, 4, 3, 4);
            picMostrar.Name = "picMostrar";
            picMostrar.Size = new Size(23, 27);
            picMostrar.SizeMode = PictureBoxSizeMode.Zoom;
            picMostrar.TabIndex = 1;
            picMostrar.TabStop = false;
            picMostrar.Click += picMostrar_Click;
            // 
            // btnRegistrarse
            // 
            btnRegistrarse.BackColor = Color.FromArgb(0, 107, 40);
            btnRegistrarse.Cursor = Cursors.Hand;
            btnRegistrarse.FlatAppearance.BorderSize = 0;
            btnRegistrarse.FlatAppearance.MouseDownBackColor = Color.FromArgb(0, 85, 32);
            btnRegistrarse.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 130, 50);
            btnRegistrarse.FlatStyle = FlatStyle.Flat;
            btnRegistrarse.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnRegistrarse.ForeColor = Color.White;
            btnRegistrarse.ImageAlign = ContentAlignment.MiddleLeft;
            btnRegistrarse.Location = new Point(40, 450);
            btnRegistrarse.Margin = new Padding(3, 4, 3, 4);
            btnRegistrarse.Name = "btnRegistrarse";
            btnRegistrarse.Size = new Size(330, 40);
            btnRegistrarse.TabIndex = 4;
            btnRegistrarse.Text = "Registrarse";
            btnRegistrarse.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnRegistrarse.UseVisualStyleBackColor = false;
            btnRegistrarse.Click += btnRegistrarse_Click;
            // 
            // lblTieneCuenta
            // 
            lblTieneCuenta.AutoSize = true;
            lblTieneCuenta.Font = new Font("Segoe UI", 9F);
            lblTieneCuenta.ForeColor = Color.FromArgb(8, 22, 63);
            lblTieneCuenta.Location = new Point(74, 520);
            lblTieneCuenta.Name = "lblTieneCuenta";
            lblTieneCuenta.Size = new Size(157, 20);
            lblTieneCuenta.TabIndex = 5;
            lblTieneCuenta.Text = "¿Ya tienes una cuenta?";
            // 
            // lnkIniciarSesion
            // 
            lnkIniciarSesion.ActiveLinkColor = Color.DarkBlue;
            lnkIniciarSesion.AutoSize = true;
            lnkIniciarSesion.Cursor = Cursors.Hand;
            lnkIniciarSesion.Font = new Font("Segoe UI", 9F);
            lnkIniciarSesion.LinkColor = Color.Blue;
            lnkIniciarSesion.Location = new Point(234, 520);
            lnkIniciarSesion.Name = "lnkIniciarSesion";
            lnkIniciarSesion.Size = new Size(89, 20);
            lnkIniciarSesion.TabIndex = 5;
            lnkIniciarSesion.TabStop = true;
            lnkIniciarSesion.Text = "Inicia sesión";
            lnkIniciarSesion.VisitedLinkColor = Color.Blue;
            lnkIniciarSesion.LinkClicked += lnkIniciarSesion_LinkClicked;
            // 
            // FrmRegistro
            // 
            AcceptButton = btnRegistrarse;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(226, 245, 235);
            ClientSize = new Size(514, 760);
            Controls.Add(picLogo);
            Controls.Add(pnlRegistro);
            Font = new Font("Segoe UI", 9F);
            ForeColor = Color.FromArgb(8, 22, 63);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            Name = "FrmRegistro";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "BolsilloFeliz - Registrarse";
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            pnlRegistro.ResumeLayout(false);
            pnlRegistro.PerformLayout();
            pnlNombres.ResumeLayout(false);
            pnlNombres.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picNombres).EndInit();
            pnlApellidos.ResumeLayout(false);
            pnlApellidos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picApellidos).EndInit();
            pnlCorreo.ResumeLayout(false);
            pnlCorreo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picCorreo).EndInit();
            pnlContrasena.ResumeLayout(false);
            pnlContrasena.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picCandado).EndInit();
            ((System.ComponentModel.ISupportInitialize)picMostrar).EndInit();
            ResumeLayout(false);
        }
    }
}






