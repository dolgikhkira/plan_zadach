using System.Text.Json.Serialization;

namespace plan_zadach
{
    /// <summary>Одна задача.</summary>
    public class TaskItem : IStatusChangeable
    {
        [JsonPropertyName("title")]
        public string Title { get; }

        [JsonPropertyName("description")]
        public string Description { get; }

        [JsonPropertyName("due_date")]
        public DateTime DueDate { get; }

        [JsonPropertyName("priority")]
        public TaskPriority Priority { get; }

        // Статус меняется только через методы интерфейса IStatusChangeable
        [JsonPropertyName("status")]
        public TaskState Status { get; private set; }

        public TaskItem(string title, string? description, DateTime dueDate,
                        TaskPriority priority, TaskState status = TaskState.Planned)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Заголовок задачи не может быть пустым.", nameof(title));

            if (!Enum.IsDefined(priority))
                throw new ArgumentOutOfRangeException(nameof(priority), "Неизвестный приоритет.");

            if (!Enum.IsDefined(status))
                throw new ArgumentOutOfRangeException(nameof(status), "Неизвестный статус.");

            Title = title.Trim();
            Description = description?.Trim() ?? string.Empty;
            DueDate = dueDate.Date;
            Priority = priority;
            Status = status;
        }

  

        public void MarkAsDone() => Status = TaskState.Done;

        public void Postpone()
        {
            if (Status == TaskState.Done)
                throw new InvalidOperationException("Выполненную задачу нельзя отложить.");

            Status = TaskState.Postponed;
        }

        public void MarkInProgress() => Status = TaskState.InProgress;

 

        [JsonIgnore]
        public bool IsOverdue => Status != TaskState.Done && DueDate < DateTime.Today;

        [JsonIgnore]
        public string DueDateText =>
            IsOverdue ? $"Срок: {DueDate:dd.MM.yyyy} (просрочено)" : $"Срок: {DueDate:dd.MM.yyyy}";

        [JsonIgnore]
        public string PriorityText => $"Приоритет: {Priority.ToRussian()}";

        [JsonIgnore]
        public string StatusText => $"Статус: {Status.ToRussian()}";
    }
}
