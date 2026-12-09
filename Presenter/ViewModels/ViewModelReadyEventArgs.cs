using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presenter.ViewModels
{
    public class ViewModelReadyEventArgs : EventArgs
    {
        public ViewModel ViewModel { get; }

        public ViewModelReadyEventArgs(ViewModel viewModel)
        {
            ViewModel = viewModel;
        }
    }
}