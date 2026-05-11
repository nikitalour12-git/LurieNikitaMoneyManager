using System;
using System.Windows.Media;

namespace LurieNikitaMoneyManager.Models
{
    public class ReminderModel
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Message { get; set; } // Для отображения (Description из БД)
        public DateTime RemindDate { get; set; } // Для отображения (DueDate из БД)
        public bool IsDismissed { get; set; } // Для отображения (IsCompleted из БД)

        // Свойства для удобного биндинга в XAML
        public string DateDisplay => RemindDate.ToString("dd.MM.yyyy");
        public Brush StatusColor => IsDismissed ? Brushes.Gray : Brushes.Green;
        public string StatusText => IsDismissed ? "Выполнено" : "Ожидает";
    }
}