using CinemaApp.Models;
using CinemaApp.Services;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace CinemaApp.Views
{
    public partial class ClientWindow : Window
    {
        private DataService _dataService;

        public ClientWindow(DataService dataService)
        {
            InitializeComponent();
            _dataService = dataService;

            LoadFilms();
            LoadTickets();

            UpdateWelcomeMessage();
        }

        private void LoadFilms()
        {
            var films = _dataService.GetFilms();
            lbFilms.ItemsSource = films;
        }

        private void LoadTickets()
        {
            var tickets = _dataService.GetUserTickets();
            dgTickets.ItemsSource = tickets;
        }

        private void UpdateWelcomeMessage()
        {
            var filmCount = _dataService.GetFilms().Count;
            var ticketCount = _dataService.GetUserTickets().Count;
            txtWelcome.Text = $"Доступно {filmCount} фильмов • Ваши билеты: {ticketCount}";
        }

        private void BtnBuyTicket_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            if (button?.Tag is int filmId)
            {
                var film = _dataService.GetFilm(filmId);
                if (film != null)
                {
                    var ticketWindow = new TicketPurchaseWindow(_dataService, film);

                    if (ticketWindow.ShowDialog() == true)
                    {
                        LoadTickets();
                        UpdateWelcomeMessage();
                        MessageBox.Show(
                            $"Билет на фильм '{film.Title}' успешно приобретен!",
                            "Покупка завершена",
                            MessageBoxButton.OK,
                            MessageBoxImage.Information);
                    }
                }
            }
        }
    }
}