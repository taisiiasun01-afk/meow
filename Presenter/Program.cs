using System;
using System.Linq;
using System.Text;
using meow.console;
using meow.winforms;

namespace Presenter
{
    internal static class Program
    {
        /// <summary>
        /// точка входа. выбирает режим работы по аргументу --console, иначе WinForms
        /// </summary>
        /// <param name="args">аргументы командной строки</param>
        [STAThread]
        private static void Main(string[] args)
        {
            bool consoleMode = args.Any(arg => string.Equals(arg, "--console", StringComparison.OrdinalIgnoreCase));

            if (consoleMode)
            {
                StartConsole();
            }
            else
            {
                StartWinForms();
            }
        }
        /// <summary>
        /// консольный режим
        /// </summary>
        private static void StartConsole()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            var view = ConsoleViewStarter.CreateView();

            var presenter = CatProgram.Create(view);

            ConsoleViewStarter.Start(view);

            GC.KeepAlive(presenter);
        }
        /// <summary>
        /// режим винформ
        /// </summary>
        private static void StartWinForms()
        {
            var view = WinFormsStarter.CreateForm();

            var presenter = CatProgram.Create(view);

            WinFormsStarter.StartForm(view);

            GC.KeepAlive(presenter);
        }
    }
}