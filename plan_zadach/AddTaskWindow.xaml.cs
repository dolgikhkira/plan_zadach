using System.Windows;
using System.Windows.Controls;

namespace plan_zadach
{
    /// <summary>Диалог создания новой задачи: заголовок, описание, срок, приоритет.</summary>
    public partial class AddTaskWindow : Window
    {
        public string TaskTitle { get; private set; } = string.Empty;
        public string TaskDescription { get; private set; } = string.Empty;
        public DateTime DueDate { get; private set; } = DateTime.Today;
        public TaskPriority Priority { get; private set; } = TaskPriority.Medium;

        public AddTaskWindow()
        {
            InitializeComponent();

            foreach (TaskPriority priority in Enum.GetValues<TaskPriority>())
                PriorityBox.Items.Add(new ComboBoxItem { Content = priority.ToRussian(), Tag = priority });

            PriorityBox.SelectedIndex = (int)TaskPriority.Medium;
            DueDatePicker.SelectedDate = DateTime.Today;
            TitleBox.Focus();
        }

        private void Ok_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TitleBox.Text))
            {
                MessageBox.Show("Введите заголовок задачи.", "Новая задача",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            if (DueDatePicker.SelectedDate is not DateTime date)
            {
                MessageBox.Show("Выберите срок выполнения.", "Новая задача",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            TaskTitle = TitleBox.Text;
            TaskDescription = DescriptionBox.Text;
            DueDate = date;
            Priority = (PriorityBox.SelectedItem as ComboBoxItem)?.Tag is TaskPriority p
                ? p
                : TaskPriority.Medium;

            DialogResult = true;
        }
    }
}
