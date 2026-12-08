using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace Presenter.ViewModels
{
    /// <summary>
    /// Реализует интерфейс ICommand для связывания команд
    /// пользовательского интерфейса с методами ViewModel
    /// </summary>
    public class RelayCommand : ICommand
    {
        /// <summary>
        /// Хранит метод, выполняемый при вызове команды
        /// </summary>
        private readonly Action execute;
        /// <summary>
        /// Хранит условие, определяющее возможность выполнения команды
        /// </summary>
        private readonly Func<bool> canExecute;
        /// <summary>
        /// Инициализирует новый экземпляр класса RelayCommand
        /// </summary>
        /// <param name="execute">>Метод, который необходимо выполнить</param>
        /// <param name="canExecute">Функция проверки возможности выполнения команды</param>
        public RelayCommand(Action execute,Func<bool> canExecute = null)
        {
            this.execute = execute;
            this.canExecute = canExecute;
        }
        /// <summary>
        /// Определяет, может ли команда быть выполнена в текущий момент
        /// </summary>
        /// <param name="parameter">Параметр команды</param>
        /// <returns>true, если команда доступна для выполнения;
        /// иначе false</returns>
        public bool CanExecute(object parameter)
        {
            return canExecute == null || canExecute();
        }
        /// <summary>
        /// Выполняет действие, связанное с командой
        /// </summary>
        /// <param name="parameter">Параметр команды</param>
        public void Execute(object parameter)
        {
            execute();
        }
        /// <summary>
        /// Событие, возникающее при изменении возможности выполнения команды
        /// </summary>
        public event EventHandler CanExecuteChanged;
        /// <summary>
        /// Вызывает событие CanExecuteChanged,
        /// уведомляя интерфейс об изменении доступности команды
        /// </summary>
        public void RaiseCanExecuteChanged()
        {
            CanExecuteChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}