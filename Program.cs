using System;
using System.Windows.Forms;

namespace AgendaWinForms
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.SetHighDpiMode(HighDpiMode.SystemAware);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Inicializar la base de datos
            Database.InitDatabase();

            Application.Run(new MainForm());
        }
    }
}
