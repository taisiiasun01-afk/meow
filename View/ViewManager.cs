using Presenter.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace Meow.Views
{
    /// <summary>
    /// Класс для управления созданием и запуском представления приложения.
    /// Связывает главное окно с соответствующей ViewModel
    /// </summary>
    public class ViewManager
    {
        /// <summary>
        /// Хранит объект ViewModelManager,
        /// отвечающий за создание моделей представления
        /// </summary>
        private readonly ViewModelManager viewModelManager;
        /// <summary>
        /// Инициализирует новый экземпляр класса ViewManager
        /// </summary>
        /// <param name="viewModelManager">Объект для управления созданием ViewModel</param>
        public ViewManager(ViewModelManager viewModelManager)
        {
            this.viewModelManager = viewModelManager;
        }
        /// <summary>
        /// Создаёт главное окно приложения
        /// </summary>
        public void Start()
        {
            var viewModel = viewModelManager.CreateCatViewModel();

            var window = new MainWindow();

            window.DataContext = viewModel;

            Application.Current.MainWindow = window;

            window.Show();
        }
    }
}