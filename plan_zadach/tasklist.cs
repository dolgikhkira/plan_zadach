using plan_zadach;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.IO;
using System.Text.Json;

namespace plan_zadach
{
    /// <summary>Список задач: добавление, удаление, фильтрация, сортировка, сохранение в JSON.</summary>
    public class TaskList
    {
        private readonly List<TaskItem> _tasks = new();

        public IReadOnlyList<TaskItem> Tasks => _tasks;

        public int Count => _tasks.Count;

        public TaskItem AddTask(string title, string? description, DateTime dueDate, TaskPriority priority)
        {
            var task = new TaskItem(title, description, dueDate, priority);
            _tasks.Add(task);
            return task;
        }

        public bool DeleteTask(TaskItem task) => _tasks.Remove(task);

       
        public List<TaskItem> GetTasks(TaskState? statusFilter, SortMode sortMode)
        {
            IEnumerable<TaskItem> result = _tasks;

            if (statusFilter.HasValue)
                result = result.Where(t => t.Status == statusFilter.Value);

            result = sortMode == SortMode.ByPriority
                ? result.OrderByDescending(t => t.Priority).ThenBy(t => t.DueDate)
                : result.OrderBy(t => t.DueDate).ThenByDescending(t => t.Priority);

            return result.ToList();
        }

       
        public void SaveToJson(string path)
        {
            var data = new
            {
                tasks = _tasks
            };

            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping, // русский текст читаемым
                Converters = { new JsonStringEnumConverter() }
            };

            File.WriteAllText(path, JsonSerializer.Serialize(data, options));
        }

        public void LoadFromJson(string path)
        {
            if (!File.Exists(path))
                return;

            string json = File.ReadAllText(path);
            using JsonDocument document = JsonDocument.Parse(json);
            JsonElement root = document.RootElement;

            // Сначала читаем всё во временный список: при ошибке текущий список не пострадает
            var loaded = new List<TaskItem>();

            foreach (JsonElement element in root.GetProperty("tasks").EnumerateArray())
            {
                string title = element.GetProperty("title").GetString() ?? "";

                string description = element.TryGetProperty("description", out JsonElement descElement)
                    ? descElement.GetString() ?? ""
                    : "";

                DateTime dueDate = element.GetProperty("due_date").GetDateTime();

                TaskPriority priority = ReadEnum(element, "priority", TaskPriority.Medium);
                TaskState status = ReadEnum(element, "status", TaskState.Planned);

                loaded.Add(new TaskItem(title, description, dueDate, priority, status));
            }

            _tasks.Clear();
            _tasks.AddRange(loaded);
        }

        private static T ReadEnum<T>(JsonElement element, string name, T fallback) where T : struct, Enum
        {
            if (element.TryGetProperty(name, out JsonElement property)
                && Enum.TryParse(property.GetString(), true, out T value)
                && Enum.IsDefined(value))
            {
                return value;
            }

            return fallback;
        }
      
        public enum SortMode
        {
            ByDate,
            ByPriority
        }
    }
}
