using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using meow.core.Interfaces;

namespace Presenter.ViewModels
{
    public sealed class ViewModelManager
    {
        private readonly ICatLogic model;

        public ViewModelManager(ICatLogic model)
        {
            this.model = model;
        }

        public CatViewModel CreateCatViewModel()
        {
            return new CatViewModel(model);
        }
    }
}