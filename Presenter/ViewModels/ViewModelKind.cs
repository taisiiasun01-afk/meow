using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presenter.ViewModels
{
    /// <summary>
    /// Определяет виды окон приложения.
    /// </summary>
    public enum ViewModelKind
    {
        /// <summary>
        /// Главное окно приложения.
        /// </summary>
        Main,

        /// <summary>
        /// Окно группировки котов.
        /// </summary>
        Grouping
    }
}
