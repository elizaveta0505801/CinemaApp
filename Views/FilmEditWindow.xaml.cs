using CinemaApp.Models;
using Microsoft.Win32;
using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace CinemaApp.Views
{
    public partial class FilmEditWindow : Window
    {
        public Film Film { get; set; }
        private string _selectedImagePath = string.Empty;

        public FilmEditWindow()
        {
            InitializeComponent();
            Film = new Film();
            this.Title = "Добавление нового фильма";
            ClearImagePreview();
        }

        public FilmEditWindow(Film film)
        {
            InitializeComponent();
            Film = film;
            LoadFilmData();
            this.Title = $"Редактирование фильма: {film.Title}";
        }

        private void LoadFilmData()
        {
            txtTitle.Text = Film.Title ?? string.Empty;
            txtGenre.Text = Film.Genre ?? string.Empty;
            txtDuration.Text = Film.Duration.ToString();
            txtPrice.Text = Film.Price.ToString();
            txtDescription.Text = Film.Description ?? string.Empty;

            if (!string.IsNullOrEmpty(Film.ImagePath) && File.Exists(Film.ImagePath))
            {
                LoadImage(Film.ImagePath);
            }
            else
            {
                ClearImagePreview();
            }
        }

        private void BtnSelectImage_Click(object sender, RoutedEventArgs e)
        {
            var openFileDialog = new OpenFileDialog
            {
                Filter = "Image files (*.jpg; *.jpeg; *.png; *.bmp)|*.jpg;*.jpeg;*.png;*.bmp|All files (*.*)|*.*",
                Title = "Выберите обложку фильма"
            };

            if (openFileDialog.ShowDialog() == true)
            {
                _selectedImagePath = openFileDialog.FileName;
                LoadImage(_selectedImagePath);
            }
        }

        private void BtnClearImage_Click(object sender, RoutedEventArgs e)
        {
            ClearImagePreview();
            _selectedImagePath = string.Empty;
        }

        

        private void ClearImagePreview()
        {
            // Просто устанавливаем null - это безопасно
            imgPreview.Source = null;
        }
       

        private void LoadImage(string imagePath)
        {
            try
            {
                var bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.UriSource = new Uri(imagePath);
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.EndInit();
                bitmap.Freeze();

                imgPreview.Source = bitmap;
                _selectedImagePath = imagePath;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки изображения: {ex.Message}",
                              "Ошибка",
                              MessageBoxButton.OK,
                              MessageBoxImage.Error);
                // Просто очищаем, не пытаемся загрузить заглушку
                imgPreview.Source = null;
            }
        }



        private ImageSource CreatePlaceholderImage()
        {
            // Создаем DrawingVisual для рисования
            var drawingVisual = new DrawingVisual();
            using (var drawingContext = drawingVisual.RenderOpen())
            {
                // Рисуем серый фон
                drawingContext.DrawRectangle(Brushes.LightGray, null, new Rect(0, 0, 180, 140));

                // Рисуем иконку фильма (текст)
                var text = new FormattedText(
                    "🎬 Нет изображения",
                    System.Globalization.CultureInfo.CurrentCulture,
                    System.Windows.FlowDirection.LeftToRight,
                    new Typeface("Arial"),
                    12,
                    Brushes.DarkGray,
                    VisualTreeHelper.GetDpi(this).PixelsPerDip);

                drawingContext.DrawText(text, new Point(40, 60));
            }

            // Конвертируем DrawingVisual в ImageSource
            var drawingImage = new DrawingImage(drawingVisual.Drawing);
            drawingImage.Freeze();
            return drawingImage;
        }

        private ImageSource CreateEmptyImage()
        {
            // Альтернативный метод - создаем пустой BitmapImage
            var bitmap = new BitmapImage();
            bitmap.BeginInit();
            bitmap.CreateOptions = BitmapCreateOptions.None;
            bitmap.EndInit();
            bitmap.Freeze();
            return bitmap;
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (ValidateInput())
            {
                try
                {
                    Film.Title = txtTitle.Text.Trim();
                    Film.Genre = txtGenre.Text.Trim();
                    Film.Duration = int.Parse(txtDuration.Text);
                    Film.Price = decimal.Parse(txtPrice.Text);
                    Film.Description = txtDescription.Text.Trim();
                    Film.ImagePath = _selectedImagePath;

                    if (!string.IsNullOrEmpty(_selectedImagePath) && File.Exists(_selectedImagePath))
                    {
                        var bitmap = new BitmapImage();
                        bitmap.BeginInit();
                        bitmap.UriSource = new Uri(_selectedImagePath);
                        bitmap.CacheOption = BitmapCacheOption.OnLoad;
                        bitmap.EndInit();
                        bitmap.Freeze();
                        Film.Image = bitmap;
                    }
                    else
                    {
                        Film.Image = null; // Теперь это допустимо, так как свойство nullable
                    }

                    if (Film.ShowTimes == null || Film.ShowTimes.Count == 0)
                    {
                        Film.ShowTimes = new System.Collections.Generic.List<DateTime>
                        {
                            DateTime.Today.AddDays(1).AddHours(18),
                            DateTime.Today.AddDays(1).AddHours(21),
                            DateTime.Today.AddDays(2).AddHours(18)
                        };
                    }

                    DialogResult = true;
                    Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при сохранении: {ex.Message}",
                                  "Ошибка",
                                  MessageBoxButton.OK,
                                  MessageBoxImage.Error);
                }
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Введите название фильма",
                              "Ошибка",
                              MessageBoxButton.OK,
                              MessageBoxImage.Error);
                txtTitle.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtGenre.Text))
            {
                MessageBox.Show("Введите жанр фильма",
                              "Ошибка",
                              MessageBoxButton.OK,
                              MessageBoxImage.Error);
                txtGenre.Focus();
                return false;
            }

            if (!int.TryParse(txtDuration.Text, out int duration) || duration <= 0)
            {
                MessageBox.Show("Введите корректную длительность (положительное число)",
                              "Ошибка",
                              MessageBoxButton.OK,
                              MessageBoxImage.Error);
                txtDuration.Focus();
                return false;
            }

            if (!decimal.TryParse(txtPrice.Text, out decimal price) || price <= 0)
            {
                MessageBox.Show("Введите корректную цену (положительное число)",
                              "Ошибка",
                              MessageBoxButton.OK,
                              MessageBoxImage.Error);
                txtPrice.Focus();
                return false;
            }

            return true;
        }
    }
}