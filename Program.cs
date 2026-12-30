using System;
using System.Windows.Forms;
using TourismManagementSystem.Forms;
using TourismManagementSystem.UI;

namespace TourismManagementSystem
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new AppContext());
        }
    }

    internal class AppContext : ApplicationContext
    {
        public AppContext()
        {
            var login = new LoginForm();
            Nav.WatchForm(login);
            login.Show();
        }
    }
}
