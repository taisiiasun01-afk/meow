using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;


namespace Meow.Views
{
    /// <summary>
    /// Класс главного окна приложения
    /// Наследуется от базового класса View и отвечает за отображение
    /// пользовательского интерфейса редактора котов
    /// </summary>
    public partial class MainWindow : View
    {
        /// <summary>
        /// Инициализирует новый экземпляр главного окна
        /// </summary>
        public MainWindow()
        {
            InitializeComponent();
        }
    }
}