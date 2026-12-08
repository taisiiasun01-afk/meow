using System.Windows;
using Presenter;
using Presenter.ViewModels;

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

            var viewModelManager =
                new ViewModelManager(model);

            var viewManager =
                new ViewManager(viewModelManager);

            viewManager.Start();
        }
    }
}
