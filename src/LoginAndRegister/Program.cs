using System;
using System.Windows.Forms;

namespace Login_and_Register
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// Flow: frmLogin -> (successful login) -> Form1 "Smartphone Management System".
        /// New accounts are created from frmLogin's register link.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new frmLogin());
        }
    }
}
