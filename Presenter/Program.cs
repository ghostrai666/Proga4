using Model;
using Laba44;

namespace Presenter
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            MainForm form = new MainForm();
            IModel model = new StudentModel();
            PresenterStudent presenter = new PresenterStudent(form, model);

            Application.Run(form);
        }
    }
}