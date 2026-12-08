using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using meow.core.Interfaces;

namespace Presenter.ViewModels
{
    /// <summary>
    /// Класс для управления созданием объектов ViewModel
    /// </summary>
    public class ViewModelManager
    {
        /// <summary>
        /// Хранит объект бизнес-логики для работы с данными о котах
        /// </summary>
        private readonly ICatLogic model;
        /// <summary>
        /// Инициализирует новый экземпляр класса ViewModelManager
        /// </summary>
        /// <param name="model">Объект бизнес-логики, реализующий интерфейс ICatLogic</param>
        public ViewModelManager(ICatLogic model)
        {
            this.model = model;
        }
        /// <summary>
        /// Создаёт новую ViewModel для управления данными о котах
        /// </summary>
        /// <returns>Созданный объект CatViewModel</returns>
        public CatViewModel CreateCatViewModel()
        {
            return new CatViewModel(model);
        }
    }
}