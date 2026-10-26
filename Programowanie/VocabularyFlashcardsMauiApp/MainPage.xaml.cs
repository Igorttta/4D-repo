/*
Zadanie – Fiszki do nauki słówek

Napisz aplikację w .NET MAUI, która pomaga powtarzać angielskie
słówka. Całość umieść na jednej stronie MainPage, bez nawigacji.

Przygotuj w programie kolekcję fiszek. Każda fiszka powinna
przechowywać angielskie słowo i jego polskie tłumaczenie:
- apple – jabłko,
- house – dom,
- dog – pies,
- book – książka,
- bike – rower.

Aplikacja powinna zawierać:
- CarouselView wyświetlający angielskie słowo na każdej karcie,
- IndicatorView pokazujący aktualną pozycję wśród fiszek,
- przycisk „Pokaż tłumaczenie”,
- Label pod karuzelą, przeznaczony na polskie tłumaczenie,
- przycisk „Zacznij od początku”.

Działanie aplikacji:
- po uruchomieniu wyświetlana jest pierwsza fiszka,
- użytkownik przegląda fiszki, przesuwając karty,
- początkowo tłumaczenie jest ukryte,
- po naciśnięciu „Pokaż tłumaczenie” wyświetl tłumaczenie słowa
  z aktualnie widocznej karty,
- po zmianie fiszki wyczyść tłumaczenie, aby użytkownik mógł
  samodzielnie przypomnieć sobie znaczenie kolejnego słowa,
- przycisk „Zacznij od początku” wyświetla pierwszą fiszkę
  i również czyści tłumaczenie.

Angielskie słowo na karcie wyświetl za pomocą bindingu.

Przykład:
Aktualna karta: house
Przed naciśnięciem przycisku: tłumaczenie niewidoczne.
Po naciśnięciu „Pokaż tłumaczenie”: dom.
Po przejściu do kolejnej fiszki: tłumaczenie ponownie niewidoczne.
*/


using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace VocabularyFlashcardsMauiApp
{
    public class Flashcard
    {
        public string English { get; set; } = "";
        public string Polish { get; set; } = "";
    }

    public class FlashcardsViewModel : INotifyPropertyChanged
    {
        private int currentPosition;

        public ObservableCollection<Flashcard> Flashcards { get; } =
            new ObservableCollection<Flashcard>
            {
                new Flashcard { English = "apple", Polish = "jabłko" },
                new Flashcard { English = "house", Polish = "dom" },
                new Flashcard { English = "dog", Polish = "pies" },
                new Flashcard { English = "book", Polish = "książka" },
                new Flashcard { English = "bike", Polish = "rower" }
            };

        public int CurrentPosition
        {
            get => currentPosition;
            set
            {
                if (currentPosition != value)
                {
                    currentPosition = value;
                    OnPropertyChanged();
                }
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        private void OnPropertyChanged(
            [CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(propertyName));
        }
    }

    public partial class MainPage : ContentPage
    {
        private readonly FlashcardsViewModel viewModel;

        public MainPage()
        {
            InitializeComponent();

            viewModel = new FlashcardsViewModel();
            BindingContext = viewModel;
        }

        private void OnShowTranslationClicked(
            object sender,
            EventArgs e)
        {
            int position = FlashcardsCarousel.Position;

            if (position >= 0 &&
                position < viewModel.Flashcards.Count)
            {
                TranslationLabel.Text =
                    viewModel.Flashcards[position].Polish;
            }
        }

        private void OnPositionChanged(
            object sender,
            PositionChangedEventArgs e)
        {
            TranslationLabel.Text = "";
        }

        private void OnRestartClicked(
            object sender,
            EventArgs e)
        {
            FlashcardsCarousel.Position = 0;

            TranslationLabel.Text = "";
        }
    }
}
