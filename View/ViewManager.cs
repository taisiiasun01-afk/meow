using Presenter;
using Presenter.ViewModels;
using System;
using System.Collections.Generic;
using System.Windows;

namespace Meow.Views
{
    /// <summary>
    /// Менеджер представлений.
    /// Сам создаёт ViewModelManager, регистрирует окна
    /// и по событиям ViewModelManager создаёт и закрывает представления.
    /// </summary>
    public sealed class ViewManager
    {
        /// <summary>
        /// Менеджер моделей представления.
        /// </summary>
        private readonly IViewModelManager viewModelManager;

        /// <summary>
        /// Хранит фабрики создания окон.
        /// </summary>
        private readonly Dictionary<ViewModelKind, Func<View>> factories =
            new Dictionary<ViewModelKind, Func<View>>();

        /// <summary>
        /// Связывает ViewModel с соответствующим окном.
        /// </summary>
        private readonly Dictionary<ViewModel, View> viewByViewModel =
            new Dictionary<ViewModel, View>();

        /// <summary>
        /// Создаёт менеджер ViewModel, регистрирует окна
        /// и подписывается на события менеджера.
        /// </summary>
        public ViewManager()
        {
            var model = CatProgram.CreateModel();

            viewModelManager = new ViewModelManager(model);

            viewModelManager.ViewModelOpened += ShowView;
            viewModelManager.ViewModelClosed += CloseView;

            RegisterViews();
        }

        /// <summary>
        /// Запускает приложение.
        /// </summary>
        public void Start()
        {
            viewModelManager.OpenMain();
        }

        /// <summary>
        /// Регистрирует соответствия между типами ViewModel и окнами.
        /// </summary>
        private void RegisterViews()
        {
            factories[ViewModelKind.Main] =
                () => new MainWindow();

            factories[ViewModelKind.Grouping] =
                () => new GroupingWindow();
        }

        /// <summary>
        /// Единственный метод создания представлений.
        /// Создаёт окно для ViewModel, назначает DataContext
        /// и отображает его.
        /// </summary>
        /// <param name="viewModel">ViewModel, для которой создаётся окно.</param>
        private void ShowView(ViewModel viewModel)
        {
            if (viewModel == null)
                throw new ArgumentNullException(nameof(viewModel));

            if (!factories.TryGetValue(viewModel.Kind, out var factory))
            {
                throw new InvalidOperationException(
                    $"Для вида {viewModel.Kind} не зарегистрировано окно.");
            }

            View view = factory();

            view.DataContext = viewModel;

            view.Closed += (sender, args) =>
                OnClosedByUser(viewModel);

            viewByViewModel.Add(viewModel, view);

            Window owner = Application.Current.MainWindow;

            if (viewModel.Kind == ViewModelKind.Main)
            {
                Application.Current.MainWindow = view;
            }
            else if (owner != null && owner.IsVisible)
            {
                view.Owner = owner;
                view.WindowStartupLocation =
                    WindowStartupLocation.CenterOwner;
            }

            view.Show();
        }

        /// <summary>
        /// Закрывает окно, соответствующее указанной ViewModel.
        /// </summary>
        /// <param name="viewModel">Закрываемая ViewModel.</param>
        private void CloseView(ViewModel viewModel)
        {
            if (viewByViewModel.TryGetValue(viewModel, out var view))
            {
                viewByViewModel.Remove(viewModel);
                view.Close();
            }
        }

        /// <summary>
        /// Обрабатывает закрытие окна пользователем.
        /// Сообщает ViewModelManager о закрытии ViewModel.
        /// </summary>
        /// <param name="viewModel">Закрытая ViewModel.</param>
        private void OnClosedByUser(ViewModel viewModel)
        {
            if (viewByViewModel.Remove(viewModel))
            {
                viewModelManager.Close(viewModel);
            }
        }
    }
}