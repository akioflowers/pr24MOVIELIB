using System.Collections.ObjectModel;
using System.Windows;
using MovieLibrary.Models;

namespace MovieLibrary
{
    public partial class MainWindow : Window
    {
        private ObservableCollection<Movie> movies = new ObservableCollection<Movie>();

        public MainWindow()
        {
            InitializeComponent();

            movies.Add(new Movie { Title = "Интерстеллар", Director = "Кристофер Нолан", Year = 2014 });
            movies.Add(new Movie { Title = "Зелёная миля", Director = "Фрэнк Дарабонт", Year = 1999 });
            movies.Add(new Movie { Title = "Начало", Director = "Кристофер Нолан", Year = 2010 });

            MoviesGrid.ItemsSource = movies;
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            AddMovieWindow window = new AddMovieWindow();
            window.Owner = this;

            if (window.ShowDialog() == true)
            {
                movies.Add(window.AddedMovie);
            }
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            Movie selectedMovie = MoviesGrid.SelectedItem as Movie;

            if (selectedMovie == null)
            {
                MessageBox.Show("Сначала выберите фильм.");
                return;
            }

            EditMovieWindow window = new EditMovieWindow(selectedMovie);
            window.Owner = this;

            if (window.ShowDialog() == true)
            {
                int index = movies.IndexOf(selectedMovie);
                movies[index] = window.EditedMovie;
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            Movie selectedMovie = MoviesGrid.SelectedItem as Movie;

            if (selectedMovie == null)
            {
                MessageBox.Show("Сначала выберите фильм.");
                return;
            }

            MessageBoxResult result = MessageBox.Show(
                "Вы действительно хотите удалить выбранный фильм?",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                movies.Remove(selectedMovie);
            }
        }
    }
}
