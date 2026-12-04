using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace WinFormsClient.Forms
{
    public partial class FrmLogin : Form
    {
        public FrmLogin()
        {
            InitializeComponent();

            Estilos.Redondear(pnlLogin, 10);
            Estilos.Redondear(btnIniciarSesion, 5);
            Estilos.Redondear(pnlCorreo, 4);
            Estilos.Redondear(pnlContrasena, 4);
        }
        public FrmLogin()
        {
            InitializeComponent();
        }

        private void lblCorreo_Click(object sender, EventArgs e)
        {

        }

        private void pnlContrasena_Paint(object sender, PaintEventArgs e)
        {

        }

        private void picMostrar_Click(object sender, EventArgs e)
        {
            txtContrasena.UseSystemPasswordChar =
                !txtContrasena.UseSystemPasswordChar;

            picMostrar.Image = txtContrasena.UseSystemPasswordChar
                ? Properties.Resources.Mostrar
                : Properties.Resources.Ocultar;
        }

    }
}
