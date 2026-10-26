/*
Zadanie – Wypożyczalnia sprzętu sportowego

Napisz aplikację w .NET MAUI, która oblicza koszt wypożyczenia
wybranego sprzętu. Całość umieść na jednej stronie MainPage,
bez nawigacji.

Przygotuj w programie kolekcję sprzętu:
- Rower – 40 zł za dzień,
- Hulajnoga – 30 zł za dzień,
- Rolki – 20 zł za dzień,
- Kajak – 50 zł za dzień.

Aplikacja powinna zawierać:
- listę sprzętu – CollectionView z możliwością wyboru jednej pozycji;
  każdy element wyświetla nazwę sprzętu i cenę za dzień,
- imię i nazwisko klienta – Entry,
- liczbę dni wypożyczenia – Stepper od 1 do 7,
- Label pokazujący aktualną liczbę dni,
- ubezpieczenie – CheckBox,
- przycisk „Oblicz koszt”,
- Label wyświetlający podsumowanie.

Aktualna liczba dni powinna być wyświetlana za pomocą bindingu,
tak aby zmieniała się automatycznie wraz z wartością Steppera.

Ubezpieczenie kosztuje dodatkowo 5 zł za każdy dzień wypożyczenia.

Po naciśnięciu przycisku oblicz koszt i wyświetl:
- imię i nazwisko klienta,
- nazwę wybranego sprzętu,
- liczbę dni,
- informację o ubezpieczeniu,
- łączny koszt wypożyczenia.

Przed obliczeniem sprawdź, czy podano imię i nazwisko oraz wybrano
sprzęt. W razie brakujących danych wyświetl odpowiedni komunikat.

Przykład:
Klient: Jan Kowalski
Sprzęt: Rower
Liczba dni: 3
Ubezpieczenie: TAK
Koszt sprzętu: 3 × 40 zł = 120 zł
Ubezpieczenie: 3 × 5 zł = 15 zł
Łącznie: 135 zł
*/


namespace OrderCostCalculatorMauiApp
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private void OnQuantityChanged(object sender, ValueChangedEventArgs e)
        {
            int quantity = (int)e.NewValue;

            QuantityLabel.Text = $"Wybrana liczba sztuk: {quantity}";
        }

        private void OnCalculateClicked(object sender, EventArgs e)
        {
            string productName = ProductNameEntry.Text?.Trim() ?? "";

            if (string.IsNullOrWhiteSpace(productName))
            {
                DisplayAlert("Błąd", "Podaj nazwę produktu.", "OK");
                return;
            }

            if (!decimal.TryParse(
                PriceEntry.Text,
                System.Globalization.NumberStyles.Number,
                System.Globalization.CultureInfo.CurrentCulture,
                out decimal price) || price < 0)
            {
                if (!decimal.TryParse(
                    PriceEntry.Text,
                    System.Globalization.NumberStyles.Number,
                    System.Globalization.CultureInfo.InvariantCulture,
                    out price) || price < 0)
                {
                    DisplayAlert(
                        "Błąd",
                        "Podaj poprawną cenę, np. 120 lub 120,50.",
                        "OK");
                    return;
                }
            }

            int quantity = (int)QuantityStepper.Value;

            decimal total = price * quantity;

            bool expressDelivery = ExpressDeliverySwitch.IsToggled;

            if (expressDelivery)
            {
                total += 15m;
            }

            string delivery = expressDelivery ? "TAK (+15 zł)" : "NIE (0 zł)";

            ResultLabel.Text =
                $"Produkt: {productName}\n" +
                $"Cena za sztukę: {price:F2} zł\n" +
                $"Liczba sztuk: {quantity}\n" +
                $"Dostawa ekspresowa: {delivery}\n" +
                $"Koszt produktów: {(price * quantity):F2} zł\n" +
                $"Koszt dostawy: {(expressDelivery ? 15m : 0m):F2} zł\n" +
                $"RAZEM: {total:F2} zł";
        }
    }
}
