using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Windows.Media;

namespace CinemaApp.Models
{
    //Film - модель фильма
    // Хранит всю информацию о фильме
    //ImageSource? сделано nullable для безопасной обработки отсутствующих изображений
    //ShowTimes содержит список доступных сеансов
    public class Film
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Genre { get; set; } = string.Empty;
        public int Duration { get; set; } // в минутах
        public decimal Price { get; set; } // в рублях

        public string ImagePath { get; set; } = string.Empty;
        public ImageSource? Image { get; set; } // Делаем nullable
        public List<DateTime> ShowTimes { get; set; } = new List<DateTime>();

        public Film() { }

        public Film(string title, string description, string genre, int duration, decimal price)
        {
            Title = title;
            Description = description;
            Genre = genre;
            Duration = duration;
            Price = price;
            ImagePath = string.Empty;
            ShowTimes = new List<DateTime>();
        }
    }
}