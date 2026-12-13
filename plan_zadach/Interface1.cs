using System.Threading.Tasks;

namespace plan_zadach
{
 
    public interface IStatusChangeable
    {
        TaskState Status { get; }
        void MarkAsDone();
        void Postpone();
        void MarkInProgress();
    }
        public enum TaskState
        {
            Planned = 0,     // Запланировано
            InProgress = 1,  // В процессе
            Done = 2,        // Выполнено
            Postponed = 3    // Отложено
        }
    public enum TaskPriority
    {
        Low = 0,     // Низкий
        Medium = 1,  // Средний
        High = 2     // Высокий
    }

}
