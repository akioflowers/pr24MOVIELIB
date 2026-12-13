using System;
using System.Windows;
using MovieLibrary.Models;

namespace MovieLibrary
{
    public partial class AddMovieWindow : Window
    {
        public Movie AddedMovie { get; private set; }

        public AddMovieWindow()
        {
            InitializeComponent();
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            string title = TitleTextBox.Text.Trim();
            string director = DirectorTextBox.Text.Trim();

            if (title == "")
            {
                MessageBox.Show("Введите название фильма.");
                return;
            }

            if (!int.TryParse(YearTextBox.Text, out int year))
            {
                MessageBox.Show("Год должен быть числом.");
                return;
            }

            if (year <= 0 || year >= DateTime.Now.Year)
            {
                MessageBox.Show("Год должен быть больше 0 и меньше текущего года.");
                return;
            }

            AddedMovie = new Movie
            {
                Title = title,
                Director = director,
                Year = year
            };

            DialogResult = true;
        }
    }
}
