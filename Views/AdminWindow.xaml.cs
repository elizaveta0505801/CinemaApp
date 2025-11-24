using CinemaApp.Models;
using CinemaApp.Services;
using CinemaApp.Views;
using System.Linq;
using System.Windows;

namespace CinemaApp.Views
{
    public partial class AdminWindow : Window
    {
        private DataService _dataService;

        public AdminWindow(DataService dataService)
        {
            InitializeComponent();
            _dataService = dataService;
            LoadFilms();
        }

        
        /// Загружает список фильмов в DataGrid
        
        private void LoadFilms()
        {
            var films = _dataService.GetFilms();
            dgFilms.ItemsSource = films;

            // Обновляем заголовок с количеством фильмов
            this.Title = $"Кинотеатр 'SinemaX' - Панель администратора ({films.Count} фильмов)";
        }

        
        /// Добавление нового фильма
        
        private void BtnAddFilm_Click(object sender, RoutedEventArgs e)
        {
            var filmEditWindow = new FilmEditWindow();
            if (filmEditWindow.ShowDialog() == true)
            {
                _dataService.AddFilm(filmEditWindow.Film);
                LoadFilms();

                MessageBox.Show("Фильм успешно добавлен!", "Успех",
                              MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        
        /// Редактирование выбранного фильма
        
        private void BtnEditFilm_Click(object sender, RoutedEventArgs e)
        {
            if (dgFilms.SelectedItem is Film selectedFilm)
            {
                var filmEditWindow = new FilmEditWindow(selectedFilm);
                if (filmEditWindow.ShowDialog() == true)
                {
                    _dataService.UpdateFilm(filmEditWindow.Film);
                    LoadFilms();

                    MessageBox.Show("Фильм успешно обновлен!", "Успех",
                                  MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            else
            {
                MessageBox.Show("Пожалуйста, выберите фильм для редактирования",
                              "Информация",
                              MessageBoxButton.OK,
                              MessageBoxImage.Information);
            }
        }

       
        /// Удаление выбранного фильма
        
        private void BtnDeleteFilm_Click(object sender, RoutedEventArgs e)
        {
            if (dgFilms.SelectedItem is Film selectedFilm)
            {
                var result = MessageBox.Show(
                    $"Вы уверены, что хотите удалить фильм '{selectedFilm.Title}'?\n\nЭто действие нельзя отменить.",
                    "Подтверждение удаления",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

                if (result == MessageBoxResult.Yes)
                {
                    _dataService.DeleteFilm(selectedFilm.Id);
                    LoadFilms();

                    MessageBox.Show("Фильм успешно удален!", "Успех",
                                  MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            else
            {
                MessageBox.Show("Пожалуйста, выберите фильм для удаления",
                              "Информация",
                              MessageBoxButton.OK,
                              MessageBoxImage.Information);
            }
        }
    }
}