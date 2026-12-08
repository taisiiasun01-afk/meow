using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Presenter.ViewModels
{
    /// <summary>
    /// Реализует интерфейс INotifyPropertyChanged для уведомления
    /// представления об изменении значений свойств
    /// </summary>
    public abstract class ViewModel : INotifyPropertyChanged
    {
        /// <summary>
        /// Событие, возникающее при изменении значения свойства.
        /// Используется для автоматического обновления данных в интерфейсе
        /// </summary>
        public event PropertyChangedEventHandler PropertyChanged;
        /// <summary>
        /// Событие, возникающее после инициализации ViewModel
        /// и сигнализирующее о её готовности к работе
        /// </summary>
        public event EventHandler Ready;
        /// <summary>
        /// Уведомляет представление об изменении указанного свойства
        /// </summary>
        /// <param name="propertyName">Имя изменённого свойства</param>
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this,new PropertyChangedEventArgs(propertyName));
        }
        /// <summary>
        /// Выполняет инициализацию ViewModel и вызывает событие Ready,
        /// сообщая о завершении начальной настройки
        /// </summary>
        public virtual void Initialize()
        {
            Ready?.Invoke(this, EventArgs.Empty);
        }
    }
}