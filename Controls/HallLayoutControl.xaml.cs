using CinemaApp.Models;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace CinemaApp.Controls
{
    public partial class HallLayoutControl : UserControl
    {
        // Делаем событие nullable с ?
        public event RoutedEventHandler? SeatSelected; //уведомляет родительское окно о выборе места

        public HallLayoutControl()
        {
            InitializeComponent();
        }

        //Устанавливает источник данных для ItemsControl
        //Автоматически вызывает перерисовку всех мест
        //DataBinding обеспечивает автоматическое обновление при изменении данных
        public void LoadSeats(List<Seat> seats)
        {
            SeatsItemsControl.ItemsSource = seats;
        }

        private void SeatButton_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            if (button?.DataContext is Seat seat) //pattern matching для приведения типа
            {
                // Проверяем на null перед вызовом
                SeatSelected?.Invoke(seat, e); //безопасный вызов события
            }
        }
    }
}