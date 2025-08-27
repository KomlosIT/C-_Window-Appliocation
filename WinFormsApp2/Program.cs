using WinFormsApp2.Forms;
using WinFormsApp2.Models.Data;

namespace WinFormsApp2
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            var context = new DatabaseItContext();
            Application.Run(new MainFrm(context));
        }
    }
}