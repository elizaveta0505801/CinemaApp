using System.Windows.Media;

namespace CinemaApp.Models
{
    //Seat - модель места в зале
    //Автоматически меняет цвет в зависимости от статуса
    //Показывает подсказку при наведении
    public class Seat
    {
        public int Number { get; set; } // Номер места (1-30)
        public bool IsOccupied { get; set; } // Занято/свободно

        // Вычисляемые свойства для привязки данных в XAML
        public SolidColorBrush Color
        {
            get
            {
                return IsOccupied ?
                    new SolidColorBrush(Colors.LightCoral) : // Красный для занятых
                    new SolidColorBrush(Colors.LightGreen);  // Зеленый для свободных
            }
        }

        public string ToolTip //Динамический текст в зависимости от статуса
        {
            get
            {
                return IsOccupied ?
                    $"Место {Number} занято" :
                    $"Место {Number} свободно";
            }
        }

        public Seat(int number, bool isOccupied = false)
        {
            Number = number;
            IsOccupied = isOccupied;
        }
    }
}