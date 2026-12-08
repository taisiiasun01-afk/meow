using DataAccessLayer.EF;
using meow.core;
using meow.core.Interfaces;
using meow.core.Logic;
using meow.core.Models;
using Microsoft.EntityFrameworkCore;
using Shared;
using System;

namespace Presenter
{
    /// <summary>
    /// класс для создания объектов бизнес-логики и Presenter
    /// </summary>
    public static class CatProgram
    {
        /// <summary>
        /// Создаёт модель для работы с данными о котах.
        /// Проверяет подключение к базе данных, создаёт репозиторий,
        /// сервис и объект бизнес-логики
        /// </summary>
        /// <returns>Объект, реализующий интерфейс ICatLogic</returns>
        /// <exception cref="Exception">возникает если нет подключения к бд</exception>
        public static ICatLogic CreateModel()
        {
            using (var context = new CatsContext())
            {
                if (!context.Database.CanConnect())
                    throw new Exception("Нет подключения к CatsDatabase");
            }

            var repository = new EntityRepository<Cat>();

            var service = new CatService(repository);

            ICatLogic model = new CatLogic(service);

            return model;
        }
        /// <summary>
        ///  Создаёт Presenter для взаимодействия представления
        /// с бизнес-логикой приложения
        /// </summary>
        /// <param name="view">Представление, реализующее интерфейс ICatView</param>
        /// <returns>созданный объект</returns>
        public static CatPresenter Create(ICatView view)
        {
            ICatLogic model = CreateModel();

            return new CatPresenter(view, model);
        }
    }
}