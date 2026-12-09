using System;
using System.Collections.Generic;
using System.Text;
using Presenter.ViewModels;

namespace View
{
    public class ViewManager
    {
        private readonly Dictionary<ViewModel, View>
            views = new Dictionary<ViewModel, View>();

        private readonly ViewModelManager viewModelManager;

        public ViewManager(
            ViewModelManager viewModelManager)
        {
            this.viewModelManager = viewModelManager;

            viewModelManager.ViewModelReady +=
                OnViewModelReady;
        }

        public void Start()
        {
            viewModelManager.Start();
        }

        private void OnViewModelReady(
            object sender,
            ViewModelReadyEventArgs e)
        {
            ViewModel viewModel = e.ViewModel;

            View view;

            if (viewModel is CatViewModel)
            {
                view = new MainWindow();
            }
            else
            {
                return;
            }

            views.Add(viewModel, view);

            view.DataContext = viewModel;

            view.Show();
        }
    }
}