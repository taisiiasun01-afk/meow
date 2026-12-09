using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace Meow.Views
{
    public class View : Window
    {
        public object ViewModel
        {
            get => DataContext;
            set => DataContext = value;
        }
    }
}