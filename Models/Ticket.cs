using System;

namespace CinemaApp.Models
{
    //Ticket - модель билета
    public class Ticket
    {
        public int Id { get; set; }
        public int FilmId { get; set; }
        public string FilmTitle { get; set; } = string.Empty;
        public DateTime ShowTime { get; set; }
        public int SeatNumber { get; set; }
        public decimal Price { get; set; }
        public DateTime PurchaseDate { get; set; }

        public Ticket() { }

        public Ticket(int filmId, string filmTitle, DateTime showTime, int seatNumber, decimal price)
        {
            FilmId = filmId;
            FilmTitle = filmTitle;
            ShowTime = showTime;
            SeatNumber = seatNumber;
            Price = price;
            PurchaseDate = DateTime.Now;
        }
    }
}