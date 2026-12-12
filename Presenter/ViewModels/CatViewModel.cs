using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
using System.Globalization;
using Shared;
using meow.core.Interfaces;

namespace Presenter.ViewModels
{
    /// <summary>
    /// Класс ViewModel для управления данными о котах
    /// Обеспечивает взаимодействие представления с бизнес-логикой,
    /// обработку пользовательских команд и обновление данных интерфейса
    /// </summary>
    public class CatViewModel : ViewModel
    {
        /// <summary>
        /// Хранит объект бизнес-логики для выполнения операций с данными о котах
        /// </summary>
        private readonly ICatLogic model;

        /// <summary>
        /// Менеджер моделей представления.
        /// </summary>
        private readonly IViewModelManager viewModelManager;

        /// <summary>
        /// Хранит информацию о выбранном коте
        /// </summary>
        private CatDto selectedCat;

        /// <summary>
        /// Хранит имя кота
        /// </summary>
        private string name;

        /// <summary>
        /// Хранит породу кота
        /// </summary>
        private string breed;

        /// <summary>
        /// Хранит возраст кота в виде строки
        /// </summary>
        private string age;

        /// <summary>
        /// Хранит вес кота в виде строки
        /// </summary>
        private string weight;

        /// <summary>
        /// Хранит окрас кота
        /// </summary>
        private string color;

        /// <summary>
        /// Хранит сообщение о результате выполнения операции
        /// </summary>
        private string statusMessage;

        /// <summary>
        /// Хранит текст с результатами группировки котов по породам
        /// </summary>
        private string groupsText;

        /// <summary>
        /// Хранит минимальный вес для фильтрации котов
        /// </summary>
        private string heavyWeight;

        /// <summary>
        /// Список котов, отображаемый в пользовательском интерфейсе
        /// BindingList обеспечивает уведомление представления об изменениях списка
        /// </summary>
        public BindingList<CatDto> Cats { get; } = new BindingList<CatDto>();

        /// <summary>
        /// Получает или задаёт выбранного кота
        /// При изменении выбранного элемента загружает его данные в поля формы
        /// </summary>
        public CatDto SelectedCat
        {
            get => selectedCat;
            set
            {
                selectedCat = value;
                OnPropertyChanged();

                if (selectedCat != null)
                    LoadSelectedCat();
            }
        }

        /// <summary>
        /// Получает или задаёт имя кота
        /// </summary>
        public string Name
        {
            get => name;
            set { name = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// Получает или задаёт породу кота
        /// </summary>
        public string Breed
        {
            get => breed;
            set { breed = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// Получает или задаёт возраст кота
        /// Значение хранится в строковом формате для привязки к полю ввода
        /// </summary>
        public string Age
        {
            get => age;
            set { age = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// Получает или задаёт вес кота
        /// Значение хранится в строковом формате для привязки к полю ввода
        /// </summary>
        public string Weight
        {
            get => weight;
            set { weight = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// Получает или задаёт окрас кота
        /// </summary>
        public string Color
        {
            get => color;
            set { color = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// Получает или задаёт сообщение о состоянии приложения
        /// и результатах выполнения пользовательских операций
        /// </summary>
        public string StatusMessage
        {
            get => statusMessage;
            set { statusMessage = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// Получает или задаёт текстовое представление результатов группировки котов
        /// </summary>
        public string GroupsText
        {
            get => groupsText;
            set { groupsText = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// Получает или задаёт минимальный вес кота,
        /// используемый при выполнении фильтрации
        /// </summary>
        public string HeavyWeight
        {
            get => heavyWeight;
            set
            {
                heavyWeight = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Команда для добавления нового кота
        /// </summary>
        public RelayCommand AddCommand { get; }

        /// <summary>
        /// Команда для изменения данных выбранного кота
        /// </summary>
        public RelayCommand UpdateCommand { get; }

        /// <summary>
        /// Команда для удаления выбранного кота
        /// </summary>
        public RelayCommand DeleteCommand { get; }

        /// <summary>
        /// Команда для очистки полей ввода
        /// </summary>
        public RelayCommand ClearCommand { get; }

        /// <summary>
        /// Команда для отображения полного списка котов
        /// </summary>
        public RelayCommand ShowAllCommand { get; }

        /// <summary>
        /// Команда для группировки котов по породам
        /// </summary>
        public RelayCommand GroupCommand { get; }

        /// <summary>
        /// Команда для поиска котов с заданным минимальным весом
        /// </summary>
        public RelayCommand HeavyCommand { get; }

        /// <summary>
        /// Создаёт ViewModel главного окна.
        /// </summary>
        /// <param name="model">Модель бизнес-логики.</param>
        /// <param name="viewModelManager">Менеджер ViewModel.</param>

        public CatViewModel(
            ICatLogic model,
            IViewModelManager viewModelManager)
        {
            this.model = model;
            this.viewModelManager = viewModelManager;

            // Инициализация команд
            AddCommand = new RelayCommand(AddCat);
            UpdateCommand = new RelayCommand(UpdateCat);
            DeleteCommand = new RelayCommand(DeleteCat);
            ClearCommand = new RelayCommand(ClearFields);
            ShowAllCommand = new RelayCommand(Refresh);
            GroupCommand = new RelayCommand(ShowGroups);
            HeavyCommand = new RelayCommand(FindHeavyCats);

            // Подписка на изменение данных
            model.DataChanged += OnDataChanged;

            // Первоначальная загрузка списка котов
            Refresh();
        }


        /// <summary>
        /// Обрабатывает событие изменения данных о котах
        /// Обновляет список котов и восстанавливает выбранный элемент,
        /// если он остался в обновлённом списке
        /// </summary>
        /// <param name="sender">Объект, вызвавший событие</param>
        /// <param name="e">Аргументы события, содержащие обновлённый список котов</param>
        private void OnDataChanged(object sender, CatsChangedEventArgs e)
        {
            int? selectedId = SelectedCat?.Id;

            Cats.RaiseListChangedEvents = false;
            Cats.Clear();

            foreach (CatDto cat in e.Cats)
                Cats.Add(cat);

            Cats.RaiseListChangedEvents = true;
            Cats.ResetBindings();

            if (selectedId.HasValue)
            {
                foreach (CatDto cat in Cats)
                {
                    if (cat.Id == selectedId.Value)
                    {
                        SelectedCat = cat;
                        return;
                    }
                }
            }

            SelectedCat = null;
        }

        /// <summary>
        /// Загружает полный список котов из бизнес-логики
        /// и обновляет данные, отображаемые в пользовательском интерфейсе
        /// </summary>
        private void Refresh()
        {
            try
            {
                var cats = model.GetAllCats();

                Cats.RaiseListChangedEvents = false;
                Cats.Clear();

                foreach (CatDto cat in cats)
                    Cats.Add(cat);

                Cats.RaiseListChangedEvents = true;
                Cats.ResetBindings();

                StatusMessage = "Список котов обновлён.";
            }
            catch (Exception ex)
            {
                StatusMessage = ex.GetBaseException().Message;
            }
        }

        /// <summary>
        /// Проверяет корректность введённых данных о коте
        /// Проверяет заполненность обязательных полей, возраст и вес
        /// </summary>
        /// <param name="parsedAge">Переменная для сохранения проверенного возраста</param>
        /// <param name="parsedWeight">Переменная для сохранения проверенного веса</param>
        /// <returns>
        /// true, если все введённые данные корректны;
        /// иначе false.
        /// </returns>
        private bool Validate(out int parsedAge, out double parsedWeight)
        {
            parsedAge = 0;
            parsedWeight = 0;

            if (string.IsNullOrWhiteSpace(Name) ||
                string.IsNullOrWhiteSpace(Breed) ||
                string.IsNullOrWhiteSpace(Color))
            {
                StatusMessage = "Заполните все поля!";
                return false;
            }

            if (!int.TryParse(Age, out parsedAge) || parsedAge < 0)
            {
                StatusMessage = "Некорректный возраст!";
                return false;
            }

            if (!double.TryParse(Weight, NumberStyles.Float, CultureInfo.CurrentCulture, out parsedWeight) || parsedWeight <= 0)
            {
                StatusMessage = "Некорректный вес!";
                return false;
            }

            return true;
        }

        /// <summary>
        /// Добавляет нового кота в систему
        /// Перед добавлением проверяет корректность введённых данных,
        /// после успешного выполнения очищает поля формы
        /// </summary>
        private void AddCat()
        {
            try
            {
                int parsedAge;
                double parsedWeight;

                if (!Validate(out parsedAge, out parsedWeight))
                    return;

                model.AddCat(
                    Name.Trim(),
                    Breed.Trim(),
                    parsedAge,
                    parsedWeight,
                    Color.Trim());

                ClearFields();

                StatusMessage = "Кот успешно добавлен!";
            }
            catch (Exception ex)
            {
                StatusMessage = ex.Message;
            }
        }

        /// <summary>
        /// Изменяет данные выбранного кота
        /// Проверяет наличие выбранного элемента и корректность введённых данных,
        /// после чего передаёт изменения в бизнес-логику
        /// </summary>
        private void UpdateCat()
        {
            try
            {
                if (SelectedCat == null)
                {
                    StatusMessage = "Выберите кота!";
                    return;
                }

                int parsedAge;
                double parsedWeight;

                if (!Validate(out parsedAge, out parsedWeight))
                    return;

                bool result = model.UpdateCat(
                    SelectedCat.Id,
                    Name.Trim(),
                    Breed.Trim(),
                    parsedAge,
                    parsedWeight,
                    Color.Trim());

                if (!result)
                {
                    StatusMessage = "Кот не найден!";
                    return;
                }

                ClearFields();
                StatusMessage = "Данные обновлены!";
            }
            catch (Exception ex)
            {
                StatusMessage = ex.Message;
            }
        }

        /// <summary>
        /// Удаляет выбранного кота из системы
        /// Проверяет наличие выбранного элемента и передаёт его идентификатор
        /// в бизнес-логику для удаления
        /// </summary>
        private void DeleteCat()
        {
            try
            {
                if (SelectedCat == null)
                {
                    StatusMessage = "Выберите кота!";
                    return;
                }

                bool result = model.DeleteCat(SelectedCat.Id);

                if (!result)
                {
                    StatusMessage = "Кот не найден!";
                    return;
                }

                SelectedCat = null;
                ClearFields();

                StatusMessage = "Кот удалён!";
            }
            catch (Exception ex)
            {
                StatusMessage = ex.Message;
            }
        }

        /// <summary>
        /// Загружает данные выбранного кота
        /// в соответствующие свойства ViewModel для отображения и редактирования
        /// </summary>
        private void LoadSelectedCat()
        {
            Name = SelectedCat.Name;
            Breed = SelectedCat.Breed;
            Age = SelectedCat.Age.ToString();
            Weight = SelectedCat.Weight.ToString(
                CultureInfo.CurrentCulture);
            Color = SelectedCat.Color;
        }

        /// <summary>
        /// Очищает все поля ввода данных о коте
        /// </summary>
        private void ClearFields()
        {
            SelectedCat = null;

            Name = "";
            Breed = "";
            Age = "";
            Weight = "";
            Color = "";
        }

        /// <summary>
        /// Выполняет группировку котов по породам
        /// и запрашивает открытие дополнительного окна.
        /// </summary>
        private void ShowGroups()
        {
            try
            {
                var groups = model.GroupByBreed();

                GroupsText = "";

                foreach (var group in groups)
                {
                    GroupsText += "Порода: " + group.Breed +
                                  " (" + group.Count + ")" +
                                  Environment.NewLine;

                    foreach (var cat in group.Cats)
                    {
                        GroupsText += "   " + cat.Name +
                                      Environment.NewLine;
                    }

                    GroupsText += Environment.NewLine;
                }

                StatusMessage = "Группировка выполнена.";
                viewModelManager.OpenGrouping(GroupsText);
                GroupsText = "";
            }
            catch (Exception ex)
            {
                StatusMessage = ex.Message;
            }
        }

        /// <summary>
        /// Выполняет поиск котов, вес которых не меньше заданного значения
        /// Проверяет корректность введённого минимального веса
        /// и обновляет список найденных котов
        /// </summary>
        private void FindHeavyCats()
        {
            double minWeight;

            if (!double.TryParse(
                HeavyWeight,
                NumberStyles.Float,
                CultureInfo.CurrentCulture,
                out minWeight) || minWeight < 0)
            {
                StatusMessage = "Введите корректный минимальный вес!";
                return;
            }

            try
            {
                var cats = model.GetAllCats()
                    .Where(cat => cat.Weight >= minWeight)
                    .ToList();

                Cats.RaiseListChangedEvents = false;
                Cats.Clear();

                foreach (var cat in cats)
                    Cats.Add(cat);

                Cats.RaiseListChangedEvents = true;
                Cats.ResetBindings();

                SelectedCat = null;
                StatusMessage = "Найдено котов: " + cats.Count;
            }
            catch (Exception ex)
            {
                StatusMessage = ex.Message;
            }
        }

        /// <summary>
        /// Определяет тип главного представления.
        /// </summary>
        public override ViewModelKind Kind =>
            ViewModelKind.Main;

       
       
    }
}