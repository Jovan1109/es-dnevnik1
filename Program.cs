using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace es_dnevnik_jovan_jovanovic
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            // prvo login, glavna forma se otvara samo ako je prijava uspesna
            using (Login login = new Login())
            {
                if (login.ShowDialog() != DialogResult.OK)
                    return;
            }
            Application.Run(new Form1());
        }
    }
}
