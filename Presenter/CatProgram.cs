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
    public static class CatProgram
    {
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

        public static CatPresenter Create(ICatView view)
        {
            ICatLogic model = CreateModel();

            return new CatPresenter(view, model);
        }
    }
}