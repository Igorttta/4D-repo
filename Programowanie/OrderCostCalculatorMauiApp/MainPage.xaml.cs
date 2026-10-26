/*
 Zadanie – Kalkulator kosztu zamówienia
Napisz aplikację w .NET MAUI, która pozwala obliczyć koszt prostego zamówienia.

Aplikacja powinna zawierać:
- pole Nazwa produktu (Entry),
- pole Cena za sztukę (Entry),
- wybór liczby sztuk za pomocą kontrolki Stepper (od 1 do 10),
- Label wyświetlający aktualnie wybraną liczbę sztuk,
- przełącznik Dostawa ekspresowa (Switch),
- przycisk Oblicz,
- Label wyświetlający podsumowanie zamówienia i końcową cenę.

Zasady obliczeń:
Koszt zamówienia oblicz według wzoru:
cena za sztukę × liczba sztuk
Jeśli użytkownik włączy dostawę ekspresową, do ceny zamówienia należy doliczyć 15 zł.

Przykład:
Produkt: Słuchawki
Cena za sztukę: 120 zł
Liczba sztuk: 3
Dostawa ekspresowa: TAK  
Wynik: 375 zł



Dla chętnych: zamiast przełącznika dostawy ekspresowej dodaj Picker, który pozwala wybrać sposób dostawy:
- Odbiór osobisty – 0 zł
- Kurier – 12 zł
- Paczkomat – 10 zł
Wybrany sposób dostawy uwzględnij podczas obliczania końcowej ceny zamówienia.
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
