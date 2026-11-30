using System;
using System.Drawing;
using System.IO;

namespace WinFormsClient.Properties
{
    internal static class Resources
    {
        public static Image Logo { get; } = Cargar("Logo.png");

        public static Image Correo { get; } = Cargar("Correo.png");

        public static Image Candado { get; } = Cargar("Candado.png");

        public static Image Usuario { get; } = Cargar("Usuario.png");

        public static Image Mostrar { get; } = Cargar("Mostrar.png");

        public static Image Ocultar { get; } = Cargar("Ocultar.png");

        public static Image Acceder { get; } = Cargar("Acceder.png");

        private static Image Cargar(string nombre)
        {
            string ruta = Path.Combine(
                AppContext.BaseDirectory,
                "Resources",
                nombre
            );

            if (!File.Exists(ruta))
                return new Bitmap(24, 24);

            using Image imagen = Image.FromFile(ruta);

            return new Bitmap(imagen);
        }
    }
}