using System;
using System.Windows.Forms;

namespace BancoApp
{
    internal static class Program
    {
        /// <summary>
        /// Punto de entrada principal de la aplicación.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // Configuración estándar generada por las plantillas de Windows Forms en .NET 8
            ApplicationConfiguration.Initialize();
            Application.Run(new Form1());
        }
    }
}
