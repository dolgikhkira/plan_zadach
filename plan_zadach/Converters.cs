using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace plan_zadach
{
    /// <summary>Статус → bool: галочка стоит, только если задача выполнена.</summary>
    public class StatusToBoolConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
            => value is TaskState state && state == TaskState.Done;

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }

    /// <summary>Приоритет → цвет кружка-чекбокса (как в Todoist): высокий – красный, средний – оранжевый, низкий – синий.</summary>
    public class PriorityToBrushConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return value switch
            {
                TaskPriority.High => new SolidColorBrush(Color.FromRgb(0xD1, 0x45, 0x3B)),
                TaskPriority.Medium => new SolidColorBrush(Color.FromRgb(0xEB, 0x89, 0x09)),
                _ => new SolidColorBrush(Color.FromRgb(0x24, 0x6F, 0xE0))
            };
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }

    /// <summary>true (задача просрочена) – красный цвет, false – спокойный серо-синий.</summary>
    public class BoolToBrushConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            bool isOverdue = value is bool b && b;
            return isOverdue
                ? new SolidColorBrush(Color.FromRgb(0xD1, 0x45, 0x3B))
                : new SolidColorBrush(Color.FromRgb(0x6B, 0x7C, 0x8F));
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }
}
