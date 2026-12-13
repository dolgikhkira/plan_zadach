using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace plan_zadach
{
    internal static class russionconvert
    {
        public static string ToRussian(this TaskState state) => state switch
        {
            TaskState.Planned => "Запланировано",
            TaskState.InProgress => "В процессе",
            TaskState.Done => "Выполнено",
            TaskState.Postponed => "Отложено",
            _ => state.ToString()
        };

        public static string ToRussian(this TaskPriority priority) => priority switch
        {
            TaskPriority.Low => "Низкий",
            TaskPriority.Medium => "Средний",
            TaskPriority.High => "Высокий",
            _ => priority.ToString()
        };
    }
}
