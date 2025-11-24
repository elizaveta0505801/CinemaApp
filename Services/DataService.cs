using CinemaApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CinemaApp.Services
{
    //Централизованное управление данными приложения
    public class DataService
    {
        private List<Film> _films;
        private List<Ticket> _tickets;
        private const string AdminPassword = "admin123";

        public DataService()
        {
            _films = new List<Film>();
            _tickets = new List<Ticket>();
            InitializeSampleData();
        }

        private void InitializeSampleData()
        {
            _films.Add(new Film
            {
                Id = 1,
                Title = "Аватар: Путь воды",
                Description = "Фантастический боевик о планете Пандора и народе Нави.",
                Genre = "Фантастика",
                Duration = 192,
                Price = 450,
                ImagePath = "", // Оставляем пустую строку вместо null
                ShowTimes = new List<DateTime>
        {
            DateTime.Today.AddHours(14),
            DateTime.Today.AddHours(18),
            DateTime.Today.AddHours(21)
        }
                // Image оставляем null - это нормально теперь
            });

            // Остальные фильмы аналогично...
        

        _films.Add(new Film
            {
                Id = 2,
                Title = "Оппенгеймер",
                Description = "Биографический фильм о создателе атомной бомбы.",
                Genre = "Биография",
                Duration = 180,
                Price = 400,
                ImagePath = "",
                ShowTimes = new List<DateTime>
                {
                    DateTime.Today.AddHours(15),
                    DateTime.Today.AddHours(19),
                    DateTime.Today.AddDays(1).AddHours(17)
                }
            });

            _films.Add(new Film
            {
                Id = 3,
                Title = "Человек-паук: Через вселенные",
                Description = "Мультфильм о приключениях Человека-паука в мультивселенной.",
                Genre = "Мультфильм",
                Duration = 117,
                Price = 380,
                ImagePath = "",
                ShowTimes = new List<DateTime>
                {
                    DateTime.Today.AddHours(12),
                    DateTime.Today.AddHours(16),
                    DateTime.Today.AddDays(1).AddHours(14)
                }
            });
        }
        //GetFilms() - возвращает список всех фильмов
        public List<Film> GetFilms()
        {
            return _films.OrderBy(f => f.Title).ToList();
        }

        public Film GetFilm(int id)
        {
            return _films.FirstOrDefault(f => f.Id == id);
        }

        //AddTicket() - добавляет новый билет
        public void AddFilm(Film film)
        {
            film.Id = _films.Count > 0 ? _films.Max(f => f.Id) + 1 : 1;
            _films.Add(film);
        }

        public void UpdateFilm(Film film)
        {
            var existingFilm = GetFilm(film.Id);
            if (existingFilm != null)
            {
                existingFilm.Title = film.Title;
                existingFilm.Description = film.Description;
                existingFilm.Genre = film.Genre;
                existingFilm.Duration = film.Duration;
                existingFilm.Price = film.Price;
                existingFilm.ShowTimes = film.ShowTimes;
                existingFilm.ImagePath = film.ImagePath;
                existingFilm.Image = film.Image;
            }
        }

        public void DeleteFilm(int id)
        {
            var film = GetFilm(id);
            if (film != null)
                _films.Remove(film);
        }

        //ValidateAdminPassword() - проверяет пароль администратора
        public bool ValidateAdminPassword(string password)
        {
            return password == AdminPassword;
        }

        //AddTicket() - добавляет новый билет
        public void AddTicket(Ticket ticket)
        {
            ticket.Id = _tickets.Count > 0 ? _tickets.Max(t => t.Id) + 1 : 1;
            ticket.PurchaseDate = DateTime.Now;
            _tickets.Add(ticket);
        }


        public List<Ticket> GetUserTickets()
        {
            return _tickets.OrderByDescending(t => t.PurchaseDate).ToList();
        }

        //GetHallLayout() - создает схему зала с занятыми/свободными местами
        public List<Seat> GetHallLayout(int filmId, DateTime showTime)
        {
            var occupiedSeats = _tickets
                .Where(t => t.FilmId == filmId && t.ShowTime == showTime)
                .Select(t => t.SeatNumber)
                .ToList();

            var seats = new List<Seat>();
            for (int i = 1; i <= 30; i++)
            {
                seats.Add(new Seat(i, occupiedSeats.Contains(i)));
            }
            return seats;
        }

        //IsSeatAvailable() - проверяет доступность места
        public bool IsSeatAvailable(int filmId, DateTime showTime, int seatNumber)
        {
            return _tickets.Count(t =>
                t.FilmId == filmId &&
                t.ShowTime == showTime &&
                t.SeatNumber == seatNumber) == 0;
        }
    }
}