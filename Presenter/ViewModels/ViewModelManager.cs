using meow.core.Interfaces;
using System;

namespace Presenter.ViewModels
{
    /// <summary>
    /// Управляет созданием и жизненным циклом ViewModel.
    /// Сообщает ViewManager об открытии и закрытии представлений.
    /// </summary>
    public class ViewModelManager : IViewModelManager
    {
        /// <summary>
        /// Хранит модель бизнес-логики.
        /// </summary>
        private readonly ICatLogic model;

        /// <summary>
        /// Возникает при открытии ViewModel.
        /// </summary>
        public event Action<ViewModel> ViewModelOpened;

        /// <summary>
        /// Возникает при закрытии ViewModel.
        /// </summary>
        public event Action<ViewModel> ViewModelClosed;

        /// <summary>
        /// Инициализирует менеджер ViewModel.
        /// </summary>
        /// <param name="model">Модель бизнес-логики.</param>
        public ViewModelManager(ICatLogic model)
        {
            this.model = model;
        }

        /// <summary>
        /// Создаёт и открывает главную ViewModel.
        /// </summary>
        public void OpenMain()
        {
            var viewModel = new CatViewModel(model, this);

            ViewModelOpened?.Invoke(viewModel);
        }

        /// <summary>
        /// Создаёт и открывает ViewModel группировки.
        /// </summary>
        /// <param name="groupsText">Результаты группировки.</param>
        public void OpenGrouping(string groupsText)
        {
            var viewModel = new GroupingViewModel(groupsText);

            ViewModelOpened?.Invoke(viewModel);
        }

        /// <summary>
        /// Сообщает о закрытии ViewModel.
        /// </summary>
        /// <param name="viewModel">Закрываемая ViewModel.</param>
        public void Close(ViewModel viewModel)
        {
            ViewModelClosed?.Invoke(viewModel);
        }
    }
}