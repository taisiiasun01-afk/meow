using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Presenter.ViewModels
{
    /// <summary>
    /// Определяет методы управления моделями представления.
    /// </summary>
    public interface IViewModelManager
    {
        /// <summary>
        /// Возникает при открытии ViewModel.
        /// </summary>
        event Action<ViewModel> ViewModelOpened;

        /// <summary>
        /// Возникает при закрытии ViewModel.
        /// </summary>
        event Action<ViewModel> ViewModelClosed;

        /// <summary>
        /// Открывает главное окно.
        /// </summary>
        void OpenMain();

        /// <summary>
        /// Открывает окно группировки котов.
        /// </summary>
        /// <param name="groupsText">Результаты группировки.</param>
        void OpenGrouping(string groupsText);

        /// <summary>
        /// Закрывает указанную ViewModel.
        /// </summary>
        /// <param name="viewModel">Закрываемая ViewModel.</param>
        void Close(ViewModel viewModel);
    }
}