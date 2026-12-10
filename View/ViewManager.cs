using Presenter.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace Meow.Views
{
    public sealed class ViewManager
    {
        private readonly ViewModelManager viewModelManager;

        public ViewManager(ViewModelManager viewModelManager)
        {
            this.viewModelManager = viewModelManager;
        }

        public void Start()
        {
            var viewModel =
                viewModelManager.CreateCatViewModel();

            var window = new MainWindow();

            window.DataContext = viewModel;

            Application.Current.MainWindow = window;

            window.Show();
        }
    }
}