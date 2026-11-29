using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace WinFormsClient.Helpers
{
    public static class Estilos
    {
        public static void Redondear(Control control, int radio)
        {
            if (control.Width <= 0 || control.Height <= 0)
                return;

            radio = Math.Min(
                radio,
                Math.Min(control.Width, control.Height) / 2);

            if (radio <= 0)
                return;

            int diametro = radio * 2;
            int ancho = control.Width;
            int alto = control.Height;

            using GraphicsPath path = new GraphicsPath();

            path.AddArc(
                0,
                0,
                diametro,
                diametro,
                180,
                90);

            path.AddArc(
                ancho - diametro,
                0,
                diametro,
                diametro,
                270,
                90);

            path.AddArc(
                ancho - diametro,
                alto - diametro,
                diametro,
                diametro,
                0,
                90);

            path.AddArc(
                0,
                alto - diametro,
                diametro,
                diametro,
                90,
                90);

            path.CloseFigure();

            Region? regionAnterior = control.Region;

            control.Region = new Region(path);

            regionAnterior?.Dispose();
        }
    }
}
