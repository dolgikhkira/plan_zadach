using System.Text.Json.Serialization;

namespace plan_zadach
{
    /// <summary>
    /// Базовый класс задачи: общие данные (заголовок, описание, срок, приоритет)
    /// и их проверка. От него наследуется TaskItem.
    /// </summary>
    public abstract class BaseTask
    {
        [JsonPropertyName("title")]
        public string Title { get; }

        [JsonPropertyName("description")]
        public string Description { get; }

        [JsonPropertyName("due_date")]
        public DateTime DueDate { get; }

        [JsonPropertyName("priority")]
        public TaskPriority Priority { get; }

        protected BaseTask(string title, string? description, DateTime dueDate, TaskPriority priority)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Заголовок задачи не может быть пустым.", nameof(title));

            if (!Enum.IsDefined(priority))
                throw new ArgumentOutOfRangeException(nameof(priority), "Неизвестный приоритет.");

            Title = title.Trim();
            Description = description?.Trim() ?? string.Empty;
            DueDate = dueDate.Date;
            Priority = priority;
        }

        /// <summary>Текст срока. Наследники могут переопределить (полиморфизм).</summary>
        [JsonIgnore]
        public virtual string DueDateText => $"Срок: {DueDate:dd.MM.yyyy}";
    }
}
