using meow.core.Interfaces;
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

        public ViewManager(ICatLogic model)
        {
            viewModelManager = new ViewModelManager(model);
            viewModelManager.ViewModelReady += OnViewModelReady;
        }

        public void Start()
        {
            viewModelManager.CreateCatViewModel();
        }

        private void OnViewModelReady(
            object sender,
            ViewModelReadyEventArgs e)
        {
            ShowView(e.ViewModel);
        }

        private void ShowView(ViewModel viewModel)
        {
            var view = new MainWindow();

            view.ViewModel = viewModel;

            Application.Current.MainWindow = view;
            view.Show();
        }
    }
}