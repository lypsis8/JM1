
using System;
using System.Globalization;
using System.Threading;
using System.Windows.Forms;

namespace boutiq
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            // CONFIGURAR FORMATO REGIONAL DE MÉXICO
            CultureInfo cultura = new CultureInfo("es-MX");

            Thread.CurrentThread.CurrentCulture = cultura;
            Thread.CurrentThread.CurrentUICulture = cultura;

            CultureInfo.DefaultThreadCurrentCulture = cultura;
            CultureInfo.DefaultThreadCurrentUICulture = cultura;

            ApplicationConfiguration.Initialize();
            Application.Run(new LOGIN());
        }
    }
}
