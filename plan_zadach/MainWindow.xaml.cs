using System.ComponentModel;
using Microsoft.Win32;
using System.IO;
using System.Windows;
using System.Windows.Controls;

namespace plan_zadach
{
    /// <summary>
    /// Главное окно: боковые кнопки – фильтр по статусу, ComboBox – сортировка,
    /// круглый чекбокс – отметка «выполнено».
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly TaskList _taskList = new();
        private TaskState? _currentFilter;   // null = «Все задачи»
        private bool _isReady;               // пока false – события ComboBox/RadioButton не обновляют список
        private bool _isSyncing;             // идёт синхронизация ComboBox «Статус» и боковых кнопок

        public MainWindow()
        {
            InitializeComponent();
            FillSortBox();
            FillStatusBox();
            LoadTasks();
            _isReady = true;
            RefreshList();
        }

        // ---------- начальная настройка ----------

        private void FillSortBox()
        {
            SortBox.Items.Add(new ComboBoxItem { Content = "По приоритету", Tag = TaskList.SortMode.ByPriority });
            SortBox.Items.Add(new ComboBoxItem { Content = "По дате", Tag = TaskList.SortMode.ByDate });
            SortBox.SelectedIndex = 0;
        }

        private void FillStatusBox()
        {
            StatusBox.Items.Add(new ComboBoxItem { Content = "Все", Tag = null });
            foreach (TaskState state in Enum.GetValues<TaskState>())
                StatusBox.Items.Add(new ComboBoxItem { Content = state.ToRussian(), Tag = state });
            StatusBox.SelectedIndex = 0;
        }

        // ---------- список ----------

        private void RefreshList()
        {
            TaskList.SortMode sort = (SortBox.SelectedItem as ComboBoxItem)?.Tag is TaskList.SortMode mode
                ? mode
                : TaskList.SortMode.ByPriority;

            List<TaskItem> view = _taskList.GetTasks(_currentFilter, sort);
            TaskListBox.ItemsSource = view;

            HeadingText.Text = _currentFilter.HasValue ? _currentFilter.Value.ToRussian() : "Все задачи";
            CounterText.Text = $"Задач: {view.Count}";
            EmptyText.Visibility = view.Count == 0 ? Visibility.Visible : Visibility.Collapsed;

            UpdateCounters();
        }

        private void UpdateCounters()
        {
            AllCount.Text = _taskList.Count.ToString();
            PlannedCount.Text = CountOf(TaskState.Planned).ToString();
            InProgressCount.Text = CountOf(TaskState.InProgress).ToString();
            PostponedCount.Text = CountOf(TaskState.Postponed).ToString();
            DoneCount.Text = CountOf(TaskState.Done).ToString();
        }

        private int CountOf(TaskState state) => _taskList.Tasks.Count(t => t.Status == state);

        // ---------- фильтр (боковые кнопки) и сортировка (ComboBox) ----------

        private void StatusButton_Checked(object sender, RoutedEventArgs e)
        {
            if (!_isReady || _isSyncing)
                return;

            _currentFilter = (sender as RadioButton)?.Tag is TaskState state ? state : null;
            SyncStatusBox();
            RefreshList();
        }

        /// <summary>Фильтр через ComboBox «Статус» (синхронно переключает боковые кнопки).</summary>
        private void Status_Changed(object sender, SelectionChangedEventArgs e)
        {
            if (!_isReady || _isSyncing)
                return;

            _currentFilter = (StatusBox.SelectedItem as ComboBoxItem)?.Tag is TaskState state ? state : null;
            SyncSidebar();
            RefreshList();
        }

        private void SyncStatusBox()
        {
            _isSyncing = true;
            foreach (ComboBoxItem item in StatusBox.Items)
            {
                if (Equals(item.Tag, _currentFilter))
                {
                    StatusBox.SelectedItem = item;
                    break;
                }
            }
            _isSyncing = false;
        }

        private void SyncSidebar()
        {
            RadioButton button = _currentFilter switch
            {
                TaskState.Planned => PlannedButton,
                TaskState.InProgress => InProgressButton,
                TaskState.Postponed => PostponedButton,
                TaskState.Done => DoneButton,
                _ => AllButton
            };

            _isSyncing = true;
            button.IsChecked = true;
            _isSyncing = false;
        }

        private void Sort_Changed(object sender, SelectionChangedEventArgs e)
        {
            if (_isReady)
                RefreshList();
        }

        // ---------- добавление ----------

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new AddTaskWindow { Owner = this };
            if (dialog.ShowDialog() != true)
                return;

            try
            {
                _taskList.AddTask(dialog.TaskTitle, dialog.TaskDescription, dialog.DueDate, dialog.Priority);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            SaveTasks();
            RefreshList();
        }

        /// <summary>Окно «Добавить несколько задач»: созданные там задачи переносятся в планировщик.</summary>
        private void AddMany_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new BatchTasksWindow { Owner = this };
            if (dialog.ShowDialog() != true)
                return;

            try
            {
                foreach (TaskItem source in dialog.Tasks)
                {
                    TaskItem task = _taskList.AddTask(source.Title, source.Description, source.DueDate, source.Priority);
                    ApplyStatus(task, source.Status);   // сохраняем статус, если задачи загружены из файла
                }
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }

            SaveTasks();
            RefreshList();
        }

        /// <summary>Устанавливает статус только через методы интерфейса IStatusChangeable.</summary>
        private static void ApplyStatus(IStatusChangeable task, TaskState status)
        {
            switch (status)
            {
                case TaskState.Done: task.MarkAsDone(); break;
                case TaskState.InProgress: task.MarkInProgress(); break;
                case TaskState.Postponed: task.Postpone(); break;
            }
        }

        // ---------- смена статуса (только через интерфейс IStatusChangeable) ----------

        /// <summary>Чекбокс: поставили галочку – «выполнено», сняли – задача возвращается «в процесс».</summary>
        private void Done_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not CheckBox box || box.DataContext is not IStatusChangeable task)
                return;

            if (box.IsChecked == true)
                ChangeStatus(task, t => t.MarkAsDone());
            else
                ChangeStatus(task, t => t.MarkInProgress());
        }

        private void InProgress_Click(object sender, RoutedEventArgs e)
        {
            if (sender is FrameworkElement { DataContext: IStatusChangeable task })
                ChangeStatus(task, t => t.MarkInProgress());
        }

        private void Postpone_Click(object sender, RoutedEventArgs e)
        {
            if (sender is FrameworkElement { DataContext: IStatusChangeable task })
                ChangeStatus(task, t => t.Postpone());
        }

        private void ChangeStatus(IStatusChangeable task, Action<IStatusChangeable> change)
        {
            try
            {
                change(task);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Планировщик задач",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }

            SaveTasks();
            RefreshList();   // обновляем всегда, чтобы чекбокс показывал реальный статус
        }

        // ---------- удаление ----------

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not FrameworkElement { DataContext: TaskItem task })
                return;

            MessageBoxResult answer = MessageBox.Show(
                $"Удалить задачу «{task.Title}»?", "Удаление задачи",
                MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (answer != MessageBoxResult.Yes)
                return;

            _taskList.DeleteTask(task);
            SaveTasks();
            RefreshList();
        }

        // ---------- сохранение и загрузка JSON через файл (диалоги) ----------

        /// <summary>Записывает текущий список задач в JSON-файл, выбранный пользователем.</summary>
        private void SaveFile_Click(object sender, RoutedEventArgs e)
        {
            TaskStorage.EnsureDirectory();

            var dialog = new SaveFileDialog
            {
                Title = "Сохранить задачи в файл",
                Filter = "JSON файлы (*.json)|*.json",
                InitialDirectory = TaskStorage.DirectoryPath,
                FileName = "tasks.json"
            };

            if (dialog.ShowDialog() != true)
                return;

            try
            {
                _taskList.SaveToJson(dialog.FileName);
                MessageBox.Show($"Задачи сохранены: {_taskList.Count} шт.", "Сохранение",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось сохранить файл.\n" + ex.Message,
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        /// <summary>Загружает список задач из JSON-файла, выбранного пользователем.</summary>
        private void LoadFile_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog
            {
                Title = "Выберите файл с задачами",
                Filter = "JSON файлы (*.json)|*.json",
                InitialDirectory = Directory.Exists(TaskStorage.DirectoryPath)
                    ? TaskStorage.DirectoryPath
                    : Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)
            };

            if (dialog.ShowDialog() != true)
                return;

            if (_taskList.Count > 0)
            {
                MessageBoxResult answer = MessageBox.Show(
                    "Текущий список задач будет заменён задачами из файла. Продолжить?",
                    "Загрузка из файла", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (answer != MessageBoxResult.Yes)
                    return;
            }

            try
            {
                _taskList.LoadFromJson(dialog.FileName);   // при ошибке текущий список не меняется
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось прочитать файл с задачами.\n" + ex.Message,
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            SaveTasks();     // обновляем и файл автосохранения
            RefreshList();
        }

        // ---------- автосохранение и загрузка при запуске ----------

        private void LoadTasks()
        {
            string path = TaskStorage.FilePath;
            if (!File.Exists(path))
                return;

            try
            {
                _taskList.LoadFromJson(path);
            }
            catch (Exception ex)
            {
                // Копия повреждённого файла, чтобы автосохранение его не затёрло
                try { File.Copy(path, path + ".bak", true); } catch { }

                MessageBox.Show(
                    "Не удалось прочитать файл с задачами. Копия сохранена рядом с ним (.bak).\n" + ex.Message,
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void SaveTasks()
        {
            try
            {
                TaskStorage.EnsureDirectory();
                _taskList.SaveToJson(TaskStorage.FilePath);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось сохранить задачи.\n" + ex.Message,
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        protected override void OnClosing(CancelEventArgs e)
        {
            SaveTasks();
            base.OnClosing(e);
        }
    }
}
