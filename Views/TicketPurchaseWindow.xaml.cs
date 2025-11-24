using CinemaApp.Models;
using CinemaApp.Services;
using System;
using System.Linq;
using System.Windows;

namespace CinemaApp.Views
{
    public partial class TicketPurchaseWindow : Window
    {
        private readonly DataService _dataService;
        private readonly Film _film;
        private int _selectedSeatNumber = 0;
        private DateTime _selectedShowTime;

        public TicketPurchaseWindow(DataService dataService, Film film)
        {
            InitializeComponent();
            _dataService = dataService;
            _film = film;

            // Подписываемся на событие после инициализации компонентов
            hallLayoutControl.SeatSelected += HallLayoutControl_SeatSelected;

            InitializeWindow();
        }

        private void InitializeWindow()
        {
            // Заполняем информацию о фильме
            txtFilmTitle.Text = $"Фильм: {_film.Title}";
            txtFilmGenre.Text = $"Жанр: {_film.Genre}";
            txtFilmDuration.Text = $"Длительность: {_film.Duration} мин";
            txtFilmPrice.Text = $"Цена: {_film.Price} руб";
            txtSelectedFilm.Text = _film.Title;

            // Заполняем время сеансов
            if (_film?.ShowTimes != null && _film.ShowTimes.Count > 0)
            {
                foreach (var showTime in _film.ShowTimes)
                {
                    cmbShowTimes.Items.Add(showTime.ToString("dd.MM.yyyy HH:mm"));
                }
                cmbShowTimes.SelectedIndex = 0;
                _selectedShowTime = _film.ShowTimes[0];
                LoadHallLayout();
            }

            UpdateSelectionInfo();
        }

        private void CmbShowTimes_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (cmbShowTimes.SelectedIndex >= 0 && _film?.ShowTimes != null)
            {
                _selectedShowTime = _film.ShowTimes[cmbShowTimes.SelectedIndex];
                _selectedSeatNumber = 0;
                LoadHallLayout();
                UpdateSelectionInfo();
            }
        }

        private void LoadHallLayout()
        {
            if (_film != null)
            {
                var seats = _dataService.GetHallLayout(_film.Id, _selectedShowTime);
                hallLayoutControl.LoadSeats(seats);
            }
        }

        private void HallLayoutControl_SeatSelected(object sender, RoutedEventArgs e)
        {
            if (sender is Seat selectedSeat && !selectedSeat.IsOccupied)
            {
                _selectedSeatNumber = selectedSeat.Number;
                UpdateSelectionInfo();
            }
        }

        private void UpdateSelectionInfo()
        {
            // Обновляем информацию о времени
            if (cmbShowTimes.SelectedIndex >= 0)
            {
                txtSelectedTime.Text = _selectedShowTime.ToString("dd.MM.yyyy HH:mm");
            }
            else
            {
                txtSelectedTime.Text = "Не выбрано";
            }

            // Обновляем информацию о месте
            if (_selectedSeatNumber > 0)
            {
                txtSelectedSeat.Text = $"Место {_selectedSeatNumber}";
                txtSelectedPrice.Text = $"{_film.Price} руб";
                btnBuy.IsEnabled = true;
            }
            else
            {
                txtSelectedSeat.Text = "Не выбрано";
                txtSelectedPrice.Text = "0 руб";
                btnBuy.IsEnabled = false;
            }
        }

        private void BtnBuy_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedSeatNumber == 0 || cmbShowTimes.SelectedIndex == -1)
            {
                MessageBox.Show("Пожалуйста, выберите время сеанса и место",
                              "Неполные данные",
                              MessageBoxButton.OK,
                              MessageBoxImage.Warning);
                return;
            }

            try
            {
                // Проверяем, не занято ли место
                if (!_dataService.IsSeatAvailable(_film.Id, _selectedShowTime, _selectedSeatNumber))
                {
                    MessageBox.Show("Это место уже занято! Пожалуйста, выберите другое место.",
                                  "Место занято",
                                  MessageBoxButton.OK,
                                  MessageBoxImage.Warning);
                    LoadHallLayout();
                    _selectedSeatNumber = 0;
                    UpdateSelectionInfo();
                    return;
                }

                // Создаем билет
                var ticket = new Ticket(_film.Id, _film.Title, _selectedShowTime, _selectedSeatNumber, _film.Price);
                _dataService.AddTicket(ticket);

                // Показываем окно с билетом
                var ticketWindow = new TicketWindow(ticket, _film);
                ticketWindow.ShowDialog();

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при покупке билета: {ex.Message}",
                              "Ошибка",
                              MessageBoxButton.OK,
                              MessageBoxImage.Error);
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        // Добавляем обработчик для очистки событий
        protected override void OnClosed(EventArgs e)
        {
            base.OnClosed(e);
            hallLayoutControl.SeatSelected -= HallLayoutControl_SeatSelected;
        }
    }
}