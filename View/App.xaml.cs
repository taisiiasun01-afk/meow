using System.Windows;
using Presenter;
using Presenter.ViewModels;

namespace Meow.Views
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var model = CatProgram.CreateModel();
            var viewManager = new ViewManager(model);

            viewManager.Start();
        }
    }
}
