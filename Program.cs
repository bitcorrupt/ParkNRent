using System;
using System.Windows.Forms;
using ParkNRent.UI; // Ensure this matches your namespace

namespace ParkNRent
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Run the Login Form first
            Application.Run(new frmLogin());
        }
    }
}