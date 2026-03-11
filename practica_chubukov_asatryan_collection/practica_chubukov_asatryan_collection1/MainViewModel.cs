using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using LibraryApp.Models;

namespace LibraryApp.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private ObservableCollection<Book> _books;
        private Book _selectedBook;
        private string _newTitle;
        private string _newAuthor;
        private int _newYear;
        private int _newisbn;
        private string _newGenre;
        private string _searchText;

        public MainViewModel()
        {
            Books = new ObservableCollection<Book>();
            LoadSampleData();
            AddBookCommand = new RelayCommand(AddBook, CanAddBook);
            RemoveBookCommand = new RelayCommand(RemoveBook, CanRemoveBook);
            EditBookCommand = new RelayCommand(EditBook, CanEditBook);
            ClearFieldsCommand = new RelayCommand(ClearFields);
        }

        public ObservableCollection<Book> Books
        {
            get => _books;
            set
            {
                _books = value;
                OnPropertyChanged(nameof(Books));
            }
        }

        public Book SelectedBook
        {
            get => _selectedBook;
            set
            {
                _selectedBook = value;
                OnPropertyChanged(nameof(SelectedBook));

                // Заполняем поля при выборе книги
                if (_selectedBook != null)
                {
                    NewTitle = _selectedBook.Title;
                    NewAuthor = _selectedBook.Author;
                    NewYear = _selectedBook.Year;
                    Newisbn = _selectedBook.isbn;
                    NewGenre = _selectedBook.Genre;
                }
            }
        }

        public string NewTitle
        {
            get => _newTitle;
            set
            {
                _newTitle = value;
                OnPropertyChanged(nameof(NewTitle));
            }
        }

        public string NewAuthor
        {
            get => _newAuthor;
            set
            {
                _newAuthor = value;
                OnPropertyChanged(nameof(NewAuthor));
            }
        }

        public int NewYear
        {
            get => _newYear;
            set
            {
                _newYear = value;
                OnPropertyChanged(nameof(NewYear));
            }
        }

        public int Newisbn
        {
            get => _newisbn;
            set
            {
                _newisbn = value;
                OnPropertyChanged(nameof(Newisbn));
            }
        }

        public string NewGenre
        {
            get => _newGenre;
            set
            {
                _newGenre = value;
                OnPropertyChanged(nameof(NewGenre));
            }
        }

        public string SearchText
        {
            get => _searchText;
            set
            {
                _searchText = value;
                OnPropertyChanged(nameof(SearchText));
                OnPropertyChanged(nameof(FilteredBooks));
            }
        }

        // Фильтрованная коллекция для поиска
        public ObservableCollection<Book> FilteredBooks
        {
            get
            {
                if (string.IsNullOrWhiteSpace(SearchText))
                    return Books;

                var filtered = Books.Where(b =>
                    b.Title.IndexOf(SearchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    b.Author.IndexOf(SearchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    b.Genre.IndexOf(SearchText, StringComparison.OrdinalIgnoreCase) >= 0
                ).ToList();

                return new ObservableCollection<Book>(filtered);
            }
        }

        // Команды
        public ICommand AddBookCommand { get; }
        public ICommand RemoveBookCommand { get; }
        public ICommand EditBookCommand { get; }
        public ICommand ClearFieldsCommand { get; }
        private void AddBook(object parameter)
        {
            var newBook = new Book
            {
                Title = NewTitle,
                Author = NewAuthor,
                Year = NewYear,
                Genre = NewGenre,
                isbn = Newisbn
            };

            Books.Add(newBook);
            ClearFields(null);
            MessageBox.Show("Книга добавлена!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private bool CanAddBook(object parameter)
        {
            return !string.IsNullOrWhiteSpace(NewTitle) &&
                   !string.IsNullOrWhiteSpace(NewAuthor) &&
                   NewYear > 0;
        }

        private void RemoveBook(object parameter)
        {
            if (SelectedBook != null)
            {
                var result = MessageBox.Show(
                    $"Удалить книгу '{SelectedBook.Title}'?",
                    "Подтверждение",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    Books.Remove(SelectedBook);
                    ClearFields(null);
                }
            }
        }

        private bool CanRemoveBook(object parameter)
        {
            return SelectedBook != null;
        }

        private void EditBook(object parameter)
        {
            if (SelectedBook != null)
            {
                SelectedBook.Title = NewTitle;
                SelectedBook.Author = NewAuthor;
                SelectedBook.Year = NewYear;
                SelectedBook.isbn = Newisbn;
                SelectedBook.Genre = NewGenre;
                MessageBox.Show("Книга обновлена!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private bool CanEditBook(object parameter)
        {
            return SelectedBook != null &&
                   !string.IsNullOrWhiteSpace(NewTitle) &&
                   !string.IsNullOrWhiteSpace(NewAuthor) &&
                   NewYear > 0;
        }

        private void ClearFields(object parameter)
        {
            NewTitle = string.Empty;
            NewAuthor = string.Empty;
            NewYear = 0;
            Newisbn = 0;
            NewGenre = string.Empty;
            SelectedBook = null;
        }

        private void LoadSampleData()
        {
            Books.Add(new Book { Title = "Война и мир", Author = "Лев Толстой", Year = 1869, isbn=1, Genre = "Роман" });
            Books.Add(new Book { Title = "Преступление и наказание", Author = "Федор Достоевский", Year = 1866, isbn = 2, Genre = "Роман" });
            Books.Add(new Book { Title = "Мастер и Маргарита", Author = "Михаил Булгаков", Year = 1967, isbn = 3, Genre = "Фантастика" });
            Books.Add(new Book { Title = "1984", Author = "Джордж Оруэлл", Year = 1949, isbn = 4, Genre = "Антиутопия" });
            Books.Add(new Book { Title = "Гарри Поттер", Author = "Дж. К. Роулинг", Year = 1997, isbn = 5, Genre = "Фэнтези" });
            Books.Add(new Book { Title = "Mein Kampf", Author = "4 10 20 13 6 18", Year = 1925, isbn = 6, Genre = "Фентези" });
            Books.Add(new Book { Title = "Библия", Author = "Иссус", Year = 1, isbn = 7, Genre = "Документалка" });
        }
    }
}

