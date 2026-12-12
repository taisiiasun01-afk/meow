namespace Presenter.ViewModels
{
    /// <summary>
    /// Модель представления окна группировки котов.
    /// </summary>
    public class GroupingViewModel : ViewModel
    {
        /// <summary>
        /// Хранит результаты группировки.
        /// </summary>
        private string groupsText;

        /// <summary>
        /// Определяет тип представления.
        /// </summary>
        public override ViewModelKind Kind =>
            ViewModelKind.Grouping;

        /// <summary>
        /// Получает или задаёт результаты группировки.
        /// </summary>
        public string GroupsText
        {
            get => groupsText;
            set
            {
                groupsText = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Создаёт ViewModel окна группировки.
        /// </summary>
        /// <param name="groupsText">Результаты группировки.</param>
        public GroupingViewModel(string groupsText)
        {
            GroupsText = groupsText;
        }
    }
}