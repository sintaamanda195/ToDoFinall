using System;
using System.Windows.Forms;

namespace FamilyRecipeBook
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Start with authentication
            Application.Run(new AuthForm());
        }
    }
}