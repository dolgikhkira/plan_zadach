using Microsoft.Win32;
using System.IO;
using System.Windows;
using System.Windows.Controls;

namespace plan_zadach
{
    /// <summary>
    /// Окно создания нескольких задач сразу. Черновые задачи хранятся в отдельном
    /// объекте TaskList; их можно сохранить в JSON-файл или загрузить из него.
    /// </summary>
    public partial class BatchTasksWindow : Window
    {
        private readonly TaskList _drafts = new();

        /// <summary>Созданные задачи (читается главным окном после нажатия «Добавить в планировщик»).</summary>
        public IReadOnlyList<TaskItem> Tasks => _drafts.Tasks;

        public BatchTasksWindow()
        {
            InitializeComponent();

            foreach (TaskPriority priority in Enum.GetValues<TaskPriority>())
                PriorityBox.Items.Add(new ComboBoxItem { Content = priority.ToRussian(), Tag = priority });

            PriorityBox.SelectedIndex = (int)TaskPriority.Medium;
            DueDatePicker.SelectedDate = DateTime.Today;
            RefreshList();
            TitleBox.Focus();
        }

        // ---------- список черновиков ----------

        private void RefreshList()
        {
            DraftsListBox.ItemsSource = _drafts.Tasks.ToList();   // порядок = порядок добавления
            CountText.Text = $"Задач в списке: {_drafts.Count}";
            EmptyText.Visibility = _drafts.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
        }

        private void AddToList_Click(object sender, RoutedEventArgs e)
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

            TaskPriority priority = (PriorityBox.SelectedItem as ComboBoxItem)?.Tag is TaskPriority p
                ? p
                : TaskPriority.Medium;

            _drafts.AddTask(TitleBox.Text, DescriptionBox.Text, date, priority);

            // Очищаем только текст – срок и приоритет остаются, удобно вводить пачкой
            TitleBox.Clear();
            DescriptionBox.Clear();
            TitleBox.Focus();
            RefreshList();
        }

        private void Remove_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not FrameworkElement { DataContext: TaskItem task })
                return;

            _drafts.DeleteTask(task);
            RefreshList();
        }

        // ---------- JSON-файл ----------

        private void SaveFile_Click(object sender, RoutedEventArgs e)
        {
            if (_drafts.Count == 0)
            {
                MessageBox.Show("Список пуст – сохранять нечего.", "Сохранение",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            TaskStorage.EnsureDirectory();

            var dialog = new SaveFileDialog
            {
                Title = "Сохранить список задач в файл",
                Filter = "JSON файлы (*.json)|*.json",
                InitialDirectory = TaskStorage.DirectoryPath,
                FileName = "tasks_batch.json"
            };

            if (dialog.ShowDialog() != true)
                return;

            try
            {
                _drafts.SaveToJson(dialog.FileName);
                MessageBox.Show($"Сохранено задач: {_drafts.Count}.", "Сохранение",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось сохранить файл.\n" + ex.Message,
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void LoadFile_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog
            {
                Title = "Выберите файл со списком задач",
                Filter = "JSON файлы (*.json)|*.json",
                InitialDirectory = Directory.Exists(TaskStorage.DirectoryPath)
                    ? TaskStorage.DirectoryPath
                    : Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)
            };

            if (dialog.ShowDialog() != true)
                return;

            if (_drafts.Count > 0)
            {
                MessageBoxResult answer = MessageBox.Show(
                    "Текущий список в этом окне будет заменён задачами из файла. Продолжить?",
                    "Загрузка из файла", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (answer != MessageBoxResult.Yes)
                    return;
            }

            try
            {
                _drafts.LoadFromJson(dialog.FileName);   // при ошибке список не меняется
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось прочитать файл.\n" + ex.Message,
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            RefreshList();
        }

        // ---------- завершение ----------

        private void Ok_Click(object sender, RoutedEventArgs e)
        {
            if (_drafts.Count == 0)
            {
                MessageBox.Show("Список пуст. Добавьте хотя бы одну задачу.", "Добавление задач",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            DialogResult = true;
        }
    }
}
