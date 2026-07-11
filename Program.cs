using System;
using System.Windows.Forms;
using gestiondereclamation.Controllers;

namespace gestiondereclamation
{
    static class Program
    {
        /// <summary>
        /// Point d'entrée principal de l'application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Initialize the database
            DatabaseInitializer dbInitializer = new DatabaseInitializer();
            dbInitializer.InitializeDatabase();

            Application.Run(new Home());
        }
    }
}