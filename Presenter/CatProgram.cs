using DataAccessLayer.EF;
using meow.core.Logic;
using meow.core.Models;
using meow.core;
using meow.core.Interfaces;
using Shared;

namespace Presenter
{
    public static class CatProgram
    {
        public static ICatLogic CreateModel()
        {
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