
using System.Windows;

namespace Meow.Views
{
    public partial class App : Application
    {
        private ViewManager viewManager;

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            viewManager = new ViewManager();
            viewManager.Start();
        }
    }
}
