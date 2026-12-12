using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Presenter.ViewModels
{
    /// <summary>
    /// Базовый класс моделей представления.
    /// Реализует уведомление об изменении свойств.
    /// </summary>
    public abstract class ViewModel : INotifyPropertyChanged
    {
        /// <summary>
        /// Определяет тип представления для данной ViewModel.
        /// </summary>
        public abstract ViewModelKind Kind { get; }

        /// <summary>
        /// Возникает при изменении свойства ViewModel.
        /// </summary>
        public event PropertyChangedEventHandler PropertyChanged;

        /// <summary>
        /// Уведомляет интерфейс об изменении свойства.
        /// </summary>
        /// <param name="propertyName">Имя изменённого свойства.</param>
        protected void OnPropertyChanged(
            [CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(propertyName));
        }
    }
}