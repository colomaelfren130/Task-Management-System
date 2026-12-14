namespace WinFormsTaskManagementSystem
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            do
            {
                UserStore.LogoutRequested = false;

                using (LoginForm login = new LoginForm())
                {
                    if (login.ShowDialog() != DialogResult.OK) return;
                }

                UserStore.Logout();

            } while (UserStore.LogoutRequested);
        https://aka.ms/applicationconfiguration.
            Application.Run(new MainMenu());
         



        }
    }
}

