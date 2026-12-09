using GymSystem.Forms;

namespace WinFormsApp1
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

            using (Welcome welcomeForm = new Welcome())
            {
                if (welcomeForm.ShowDialog() == DialogResult.OK && welcomeForm.LoggedInMember != null)
                {
                    Application.Run(new MainForm(welcomeForm.LoggedInMember));
                }
            }
        }
    }
}