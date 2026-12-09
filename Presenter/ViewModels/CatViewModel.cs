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
    public class CatViewModel : ViewModel
    {
        private readonly ICatLogic model;

        private CatDto selectedCat;

        private string name;
        private string breed;
        private string age;
        private string weight;
        private string color;
        private string statusMessage;
        private string groupsText;
        private string heavyWeight;

        public BindingList<CatDto> Cats { get; } = new BindingList<CatDto>();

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

        public string Name
        {
            get => name;
            set { name = value; OnPropertyChanged(); }
        }

        public string Breed
        {
            get => breed;
            set { breed = value; OnPropertyChanged(); }
        }

        public string Age
        {
            get => age;
            set { age = value; OnPropertyChanged(); }
        }

        public string Weight
        {
            get => weight;
            set { weight = value; OnPropertyChanged(); }
        }

        public string Color
        {
            get => color;
            set { color = value; OnPropertyChanged(); }
        }

        public string StatusMessage
        {
            get => statusMessage;
            set { statusMessage = value; OnPropertyChanged(); }
        }

        public string GroupsText
        {
            get => groupsText;
            set { groupsText = value; OnPropertyChanged(); }
        }
        public string HeavyWeight
        {
            get => heavyWeight;
            set
            {
                heavyWeight = value;
                OnPropertyChanged();
            }
        }

        public RelayCommand AddCommand { get; }
        public RelayCommand UpdateCommand { get; }
        public RelayCommand DeleteCommand { get; }
        public RelayCommand ClearCommand { get; }
        public RelayCommand ShowAllCommand { get; }
        public RelayCommand GroupCommand { get; }
        public RelayCommand HeavyCommand { get; }

        public CatViewModel(ICatLogic model)
        {
            this.model = model;

            AddCommand = new RelayCommand(AddCat);
            UpdateCommand = new RelayCommand(UpdateCat);
            DeleteCommand = new RelayCommand(DeleteCat);
            ClearCommand = new RelayCommand(ClearFields);
            ShowAllCommand = new RelayCommand(Refresh);
            GroupCommand = new RelayCommand(ShowGroups);
            HeavyCommand = new RelayCommand(FindHeavyCats);

            model.DataChanged += OnDataChanged;

            Refresh();

        }

        private void OnDataChanged(object sender,CatsChangedEventArgs e)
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

        private bool Validate(out int parsedAge,out double parsedWeight)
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

            if (!int.TryParse(Age, out parsedAge) ||parsedAge < 0)
            {
                StatusMessage = "Некорректный возраст!";
                return false;
            }

            if (!double.TryParse(Weight,NumberStyles.Float,CultureInfo.CurrentCulture,out parsedWeight) ||parsedWeight <= 0)
            {
                StatusMessage = "Некорректный вес!";
                return false;
            }

            return true;
        }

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

        private void LoadSelectedCat()
        {
            Name = SelectedCat.Name;
            Breed = SelectedCat.Breed;
            Age = SelectedCat.Age.ToString();
            Weight = SelectedCat.Weight.ToString(
                CultureInfo.CurrentCulture);
            Color = SelectedCat.Color;
        }

        private void ClearFields()
        {
            Name = "";
            Breed = "";
            Age = "";
            Weight = "";
            Color = "";
        }

        private void ShowGroups()
        {
            try
            {
                var groups = model.GroupByBreed();

                GroupsText = "";

                foreach (var group in groups)
                {
                    GroupsText +="Порода: " + group.Breed +" (" + group.Count + ")" +Environment.NewLine;

                    foreach (var cat in group.Cats)
                    {
                        GroupsText += "   " + cat.Name +Environment.NewLine;
                    }

                    GroupsText += Environment.NewLine;
                }

                StatusMessage = "Группировка выполнена.";
            }
            catch (Exception ex)
            {
                StatusMessage = ex.Message;
            }
        }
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

        public override void Initialize()
        {
            Refresh();
            base.Initialize();
        }
    }
}