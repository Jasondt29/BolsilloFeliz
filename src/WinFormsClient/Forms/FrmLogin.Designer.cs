namespace WinFormsClient.Forms
{
    partial class FrmLogin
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmLogin));
            lblTitulo = new Label();
            lblCorreo = new Label();
            lblContrasena = new Label();
            pnlLogin = new Panel();
            lnkRegistro = new LinkLabel();
            lblSinCuenta = new Label();
            btnIniciarSesion = new Button();
            chkRecordarme = new CheckBox();
            pnlContrasena = new Panel();
            picCandado = new PictureBox();
            picMostrar = new PictureBox();
            txtContrasena = new TextBox();
            pnlCorreo = new Panel();
            picCorreo = new PictureBox();
            txtCorreo = new TextBox();
            picLogo = new PictureBox();
            pnlLogin.SuspendLayout();
            pnlContrasena.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picCandado).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picMostrar).BeginInit();
            pnlCorreo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picCorreo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 238);
            lblTitulo.ForeColor = Color.FromArgb(8, 22, 63);
            lblTitulo.Location = new Point(0, 15);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(365, 35);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Iniciar sesión";
            lblTitulo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblCorreo
            // 
            lblCorreo.AutoSize = true;
            lblCorreo.Font = new Font("Segoe UI", 10F);
            lblCorreo.Location = new Point(20, 60);
            lblCorreo.Name = "lblCorreo";
            lblCorreo.Size = new Size(124, 19);
            lblCorreo.TabIndex = 1;
            lblCorreo.Text = "Correo electrónico:";
            lblCorreo.Click += lblCorreo_Click;
            // 
            // lblContrasena
            // 
            lblContrasena.AutoSize = true;
            lblContrasena.Font = new Font("Segoe UI", 10F);
            lblContrasena.Location = new Point(20, 130);
            lblContrasena.Name = "lblContrasena";
            lblContrasena.Size = new Size(82, 19);
            lblContrasena.TabIndex = 2;
            lblContrasena.Text = "Contraseña:";
            // 
            // pnlLogin
            // 
            pnlLogin.BackColor = Color.FromArgb(241, 248, 244);
            pnlLogin.BorderStyle = BorderStyle.FixedSingle;
            pnlLogin.Controls.Add(lnkRegistro);
            pnlLogin.Controls.Add(lblSinCuenta);
            pnlLogin.Controls.Add(btnIniciarSesion);
            pnlLogin.Controls.Add(lblTitulo);
            pnlLogin.Controls.Add(chkRecordarme);
            pnlLogin.Controls.Add(lblCorreo);
            pnlLogin.Controls.Add(lblContrasena);
            pnlLogin.Controls.Add(pnlContrasena);
            pnlLogin.Controls.Add(pnlCorreo);
            pnlLogin.Location = new Point(40, 120);
            pnlLogin.Name = "pnlLogin";
            pnlLogin.Size = new Size(365, 330);
            pnlLogin.TabIndex = 3;
            // 
            // lnkRegistro
            // 
            lnkRegistro.AutoSize = true;
            lnkRegistro.Cursor = Cursors.Hand;
            lnkRegistro.Font = new Font("Segoe UI", 9F);
            lnkRegistro.Location = new Point(230, 290);
            lnkRegistro.Name = "lnkRegistro";
            lnkRegistro.Size = new Size(59, 15);
            lnkRegistro.TabIndex = 4;
            lnkRegistro.TabStop = true;
            lnkRegistro.Text = "Regístrate";
            // 
            // lblSinCuenta
            // 
            lblSinCuenta.AutoSize = true;
            lblSinCuenta.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSinCuenta.Location = new Point(65, 290);
            lblSinCuenta.Name = "lblSinCuenta";
            lblSinCuenta.Size = new Size(129, 15);
            lblSinCuenta.TabIndex = 5;
            lblSinCuenta.Text = "¿No tienes una cuenta?";
            // 
            // btnIniciarSesion
            // 
            btnIniciarSesion.BackColor = Color.FromArgb(0, 107, 40);
            btnIniciarSesion.Cursor = Cursors.Hand;
            btnIniciarSesion.FlatStyle = FlatStyle.Flat;
            btnIniciarSesion.Font = new Font("Segoe UI", 11F);
            btnIniciarSesion.ForeColor = Color.White;
            btnIniciarSesion.Location = new Point(20, 240);
            btnIniciarSesion.Name = "btnIniciarSesion";
            btnIniciarSesion.Size = new Size(325, 38);
            btnIniciarSesion.TabIndex = 3;
            btnIniciarSesion.Text = "Iniciar sesión";
            btnIniciarSesion.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnIniciarSesion.UseVisualStyleBackColor = false;
            // 
            // chkRecordarme
            // 
            chkRecordarme.AutoSize = true;
            chkRecordarme.Font = new Font("Segoe UI", 10F);
            chkRecordarme.Location = new Point(20, 205);
            chkRecordarme.Name = "chkRecordarme";
            chkRecordarme.Size = new Size(101, 23);
            chkRecordarme.TabIndex = 2;
            chkRecordarme.Text = "Recordarme";
            chkRecordarme.UseVisualStyleBackColor = true;
            // 
            // pnlContrasena
            // 
            pnlContrasena.Controls.Add(picCandado);
            pnlContrasena.Controls.Add(picMostrar);
            pnlContrasena.Controls.Add(txtContrasena);
            pnlContrasena.Location = new Point(20, 155);
            pnlContrasena.Name = "pnlContrasena";
            pnlContrasena.Size = new Size(325, 35);
            pnlContrasena.TabIndex = 0;
            pnlContrasena.Paint += pnlContrasena_Paint;
            // 
            // picCandado
            // 
            picCandado.Image = (Image)resources.GetObject("picCandado.Image");
            picCandado.Location = new Point(8, 7);
            picCandado.Name = "picCandado";
            picCandado.Size = new Size(20, 20);
            picCandado.TabIndex = 10;
            picCandado.TabStop = false;
            // 
            // picMostrar
            // 
            picMostrar.Cursor = Cursors.Hand;
            picMostrar.Image = (Image)resources.GetObject("picMostrar.Image");
            picMostrar.Location = new Point(292, 7);
            picMostrar.Name = "picMostrar";
            picMostrar.Size = new Size(20, 20);
            picMostrar.SizeMode = PictureBoxSizeMode.Zoom;
            picMostrar.TabIndex = 11;
            picMostrar.TabStop = false;
            picMostrar.Click += picMostrar_Click;
            // 
            // txtContrasena
            // 
            txtContrasena.BorderStyle = BorderStyle.None;
            txtContrasena.Font = new Font("Segoe UI", 11F);
            txtContrasena.Location = new Point(38, 7);
            txtContrasena.Name = "txtContrasena";
            txtContrasena.PlaceholderText = "Contraseña";
            txtContrasena.Size = new Size(245, 20);
            txtContrasena.TabIndex = 1;
            txtContrasena.UseSystemPasswordChar = true;
            // 
            // pnlCorreo
            // 
            pnlCorreo.BackColor = Color.White;
            pnlCorreo.BorderStyle = BorderStyle.FixedSingle;
            pnlCorreo.Controls.Add(picCorreo);
            pnlCorreo.Controls.Add(txtCorreo);
            pnlCorreo.Location = new Point(20, 85);
            pnlCorreo.Name = "pnlCorreo";
            pnlCorreo.Size = new Size(325, 35);
            pnlCorreo.TabIndex = 6;
            // 
            // picCorreo
            // 
            picCorreo.Image = (Image)resources.GetObject("picCorreo.Image");
            picCorreo.Location = new Point(8, 7);
            picCorreo.Name = "picCorreo";
            picCorreo.Size = new Size(20, 20);
            picCorreo.SizeMode = PictureBoxSizeMode.Zoom;
            picCorreo.TabIndex = 9;
            picCorreo.TabStop = false;
            // 
            // txtCorreo
            // 
            txtCorreo.BackColor = Color.White;
            txtCorreo.BorderStyle = BorderStyle.None;
            txtCorreo.Font = new Font("Segoe UI", 11F);
            txtCorreo.Location = new Point(38, 7);
            txtCorreo.Name = "txtCorreo";
            txtCorreo.PlaceholderText = "Correo electrónico";
            txtCorreo.Size = new Size(275, 20);
            txtCorreo.TabIndex = 0;
            // 
            // picLogo
            // 
            picLogo.BackColor = Color.Transparent;
            picLogo.Image = (Image)resources.GetObject("picLogo.Image");
            picLogo.Location = new Point(85, 20);
            picLogo.Name = "picLogo";
            picLogo.Size = new Size(275, 85);
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picLogo.TabIndex = 4;
            picLogo.TabStop = false;
            // 
            // FrmLogin
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(226, 245, 235);
            ClientSize = new Size(444, 471);
            Controls.Add(picLogo);
            Controls.Add(pnlLogin);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            FormScreenCaptureMode = ScreenCaptureMode.HideContent;
            MaximizeBox = false;
            Name = "FrmLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "BolsilloFeliz - Iniciar sesión";
            pnlLogin.ResumeLayout(false);
            pnlLogin.PerformLayout();
            pnlContrasena.ResumeLayout(false);
            pnlContrasena.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picCandado).EndInit();
            ((System.ComponentModel.ISupportInitialize)picMostrar).EndInit();
            pnlCorreo.ResumeLayout(false);
            pnlCorreo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picCorreo).EndInit();
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            ResumeLayout(false);
        }

        #endregion

        // Declaración de controles
        private Label lblTitulo;
        private Label lblCorreo;
        private Label lblContrasena;
        private Panel pnlLogin;
        private PictureBox picLogo;
        private Label lblSinCuenta;
        private Panel pnlCorreo;
        private Panel pnlContrasena;
        private TextBox txtCorreo;
        private TextBox txtContrasena;
        private PictureBox picCorreo;
        private PictureBox picCandado;
        private PictureBox picMostrar;
        private CheckBox chkRecordarme;
        private Button btnIniciarSesion;
        private LinkLabel lnkRegistro;
    }
}