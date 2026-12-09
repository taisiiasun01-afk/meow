using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using meow.core.Interfaces;

namespace Presenter.ViewModels
{
    public class ViewModelManager
    {
        private readonly ICatLogic model;

        public event EventHandler<ViewModelReadyEventArgs>
            ViewModelReady;

        public ViewModelManager(ICatLogic model)
        {
            this.model = model;
        }

        public void Start()
        {
            CatViewModel viewModel = new CatViewModel(model);

            viewModel.Ready += OnViewModelReady;

            viewModel.Initialize();
        }

        private void OnViewModelReady(
            object sender,
            EventArgs e)
        {
            ViewModel viewModel = sender as ViewModel;

            if (viewModel != null)
            {
                ViewModelReady?.Invoke(
                    this,
                    new ViewModelReadyEventArgs(viewModel));
            }
        }
    }
}