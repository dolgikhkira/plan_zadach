using System.Text.Json.Serialization;

namespace plan_zadach
{
    /// <summary>Одна задача.</summary>
    public class TaskItem : BaseTask, IStatusChangeable
    {
        // Статус меняется только через методы интерфейса IStatusChangeable
        [JsonPropertyName("status")]
        public TaskState Status { get; private set; }

        public TaskItem(string title, string? description, DateTime dueDate,
                        TaskPriority priority, TaskState status = TaskState.Planned)
            : base(title, description, dueDate, priority)
        {
            if (!Enum.IsDefined(status))
                throw new ArgumentOutOfRangeException(nameof(status), "Неизвестный статус.");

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
        public override string DueDateText =>
            IsOverdue ? $"Срок: {DueDate:dd.MM.yyyy} (просрочено)" : $"Срок: {DueDate:dd.MM.yyyy}";

        [JsonIgnore]
        public string PriorityText => $"Приоритет: {Priority.ToRussian()}";

        [JsonIgnore]
        public string StatusText => $"Статус: {Status.ToRussian()}";
    }
}
