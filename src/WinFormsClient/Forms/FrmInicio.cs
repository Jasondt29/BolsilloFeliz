using WinFormsClient.Helpers;

namespace WinFormsClient.Forms
{
    public partial class FrmInicio : Form
    {
        public FrmInicio()
        {
            InitializeComponent();

            Navegacion.Configurar(this);
        }
    }
}