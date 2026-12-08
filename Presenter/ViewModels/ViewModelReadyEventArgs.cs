using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presenter.ViewModels
{
    /// <summary>
    /// Предоставляет данные для события, возникающего при готовности ViewModel
    /// </summary>
    public class ViewModelReadyEventArgs : EventArgs
    {
        /// <summary>
        /// Получает объект ViewModel, который был создан и готов к использованию
        /// </summary>
        public ViewModel ViewModel { get; }
        /// <summary>
        /// Инициализирует новый экземпляр класса ViewModelReadyEventArgs
        /// </summary>
        /// <param name="viewModel">Созданный объект ViewModel</param>
        public ViewModelReadyEventArgs(ViewModel viewModel)
        {
            ViewModel = viewModel;
        }
    }
}