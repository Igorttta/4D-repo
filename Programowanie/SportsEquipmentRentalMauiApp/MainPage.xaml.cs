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


using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace SportsEquipmentRentalMauiApp
{
    public class Equipment
    {
        public string Name { get; set; } = "";
        public decimal Price { get; set; }
    }

    public class RentalViewModel : INotifyPropertyChanged
    {
        private int days = 1;
        private Equipment? selectedEquipment;

        public ObservableCollection<Equipment> EquipmentList { get; } =
            new ObservableCollection<Equipment>
            {
                new Equipment { Name = "Rower", Price = 40m },
                new Equipment { Name = "Hulajnoga", Price = 30m },
                new Equipment { Name = "Rolki", Price = 20m },
                new Equipment { Name = "Kajak", Price = 50m }
            };

        public int Days
        {
            get => days;
            set
            {
                if (days != value)
                {
                    days = value;
                    OnPropertyChanged();
                }
            }
        }

        public Equipment? SelectedEquipment
        {
            get => selectedEquipment;
            set
            {
                if (selectedEquipment != value)
                {
                    selectedEquipment = value;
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
        private readonly RentalViewModel viewModel;

        public MainPage()
        {
            InitializeComponent();

            viewModel = new RentalViewModel();
            BindingContext = viewModel;
        }

        private async void OnCalculateClicked(
            object sender,
            EventArgs e)
        {
            string customerName = CustomerEntry.Text?.Trim() ?? "";

            if (string.IsNullOrWhiteSpace(customerName))
            {
                await DisplayAlert(
                    "Brak danych",
                    "Podaj imię i nazwisko klienta.",
                    "OK");
                return;
            }

            if (viewModel.SelectedEquipment == null)
            {
                await DisplayAlert(
                    "Brak wyboru",
                    "Wybierz sprzęt z listy.",
                    "OK");
                return;
            }

            Equipment equipment = viewModel.SelectedEquipment;
            int days = viewModel.Days;
            bool insurance = InsuranceCheckBox.IsChecked;

            decimal equipmentCost = equipment.Price * days;

            decimal insuranceCost = insurance ? 5m * days : 0m;

            decimal totalCost = equipmentCost + insuranceCost;

            string insuranceText = insurance ? "TAK" : "NIE";

            ResultLabel.Text =
                $"Klient: {customerName}\n" +
                $"Sprzęt: {equipment.Name}\n" +
                $"Cena za dzień: {equipment.Price:F2} zł\n" +
                $"Liczba dni: {days}\n" +
                $"Ubezpieczenie: {insuranceText}\n" +
                $"Koszt sprzętu: {days} × {equipment.Price:F2} zł = {equipmentCost:F2} zł\n" +
                $"Koszt ubezpieczenia: {insuranceCost:F2} zł\n" +
                $"ŁĄCZNIE: {totalCost:F2} zł";
        }
    }
}
