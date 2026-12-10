using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presenter.ViewModels
{
    public interface IViewManager
    {
        void ShowView(ViewKey key, ViewModel viewModel);
    }
}
