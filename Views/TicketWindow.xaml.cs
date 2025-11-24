using CinemaApp.Models;
using System.Windows;

namespace CinemaApp.Views
{
    public partial class TicketWindow : Window
    {
        public TicketWindow(Ticket ticket, Film film)
        {
            InitializeComponent();

            txtFilm.Text = $"Фильм: {ticket.FilmTitle}";
            txtGenre.Text = $"Жанр: {film.Genre}";
            txtDateTime.Text = ticket.ShowTime.ToString("dd.MM.yyyy HH:mm");
            txtHall.Text = "Зал 1";
            txtSeat.Text = $"Место {ticket.SeatNumber}";
            txtPrice.Text = $"{ticket.Price} руб";
            txtTicketId.Text = $"#{ticket.Id:D6}";
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}