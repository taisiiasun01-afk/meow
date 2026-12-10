using Presenter;
using Presenter.ViewModels;
using System.Windows;
using System.Windows.Input;

namespace Meow.Views
{
    /// <summary>
    /// Главный класс WPF-приложения
    /// </summary>
    public partial class App : Application
    {
        /// <summary>
        /// Выполняет запуск приложения
        /// </summary>
        /// <param name="e"></param>
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var model = CatProgram.CreateModel();
            var viewModelManager = new ViewModelManager(model);
            var viewModel = viewModelManager.CreateCatViewModel();

            var viewManager = new ViewManager();
            viewManager.ShowView(ViewKey.Main, viewModel);
        }
    }
}
