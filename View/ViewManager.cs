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

        public void ShowView(ViewKey key, ViewModel viewModel)
        {
            if (viewModel == null) throw new ArgumentNullException(nameof(viewModel));

            Window window = null;

            if (key == ViewKey.Main)
            {
                window = new MainWindow();
                window.DataContext = viewModel;

                Application.Current.MainWindow = window;
                window.Show();
            }
            else if (key == ViewKey.Grouping)
            {
                window = new GroupingWindow();
                window.DataContext = viewModel;

                window.Owner = Application.Current.MainWindow;
                window.ShowDialog();
            }
            else
            {
                throw new ArgumentException("Неизвестный ключ", nameof(key));
            }
        }
    }
}