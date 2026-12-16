
using System.Windows;

namespace Meow.Views
{
    public partial class App : Application
    {
        /// <summary>
        /// Менеджер представлений, отвечающий за создание и отображение окон приложения
        /// </summary>
        private ViewManager viewManager;
        /// <summary>
        /// Выполняет запуск приложения, создаёт менеджер представлений
        /// и открывает главное окно
        /// </summary>
        /// <param name="e">Аргументы события запуска приложения</param>
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            viewManager = new ViewManager();
            viewManager.Start();
        }
    }
}
