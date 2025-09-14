using System;
using System.Windows.Forms;

namespace SA_BankProgramme_With_Text_Files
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
            Application.Run(new frmBankProgramme());
        }
    }
}
