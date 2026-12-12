using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presenter.ViewModels
{
    /// <summary>
    /// Определяет интерфейс управления дополнительными представлениями.
    /// </summary>
    public interface IViewManager
    {
        /// <summary>
        /// Открывает дополнительное представление.
        /// </summary>
        /// <param name="viewModel">Модель представления.</param>
        void ShowSubView(ViewModel viewModel);
    }
}