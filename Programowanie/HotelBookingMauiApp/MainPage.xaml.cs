/*
Zadanie – Rezerwacja pokoju hotelowego
Napisz aplikację w .NET MAUI, która pozwala przygotować prostą rezerwację pokoju hotelowego.

Użytkownik powinien podać następujące informacje:
- Imię i nazwisko – Entry,
- Adres e-mail – Entry,
- Data przyjazdu – DatePicker,
- Liczba nocy – Stepper (od 1 do 14),
- Liczba osób – Stepper (od 1 do 4),
- Rodzaj pokoju – Picker:
  - Pokój jednoosobowy – 200 zł / noc,
  - Pokój dwuosobowy – 300 zł / noc,
  - Apartament – 500 zł / noc,
- Śniadanie – Switch – dodatkowo 40 zł za osobę za każdą noc,
- Miejsce parkingowe – CheckBox – dodatkowo 30 zł za każdą noc,
- przycisk Oblicz koszt – Button,
- Label wyświetlający podsumowanie rezerwacji.

Aktualna liczba nocy oraz liczba osób powinna być wyświetlana obok odpowiednich kontrolek Stepper. Wykorzystaj do tego binding, tak aby wartości zmieniały się automatycznie.
Po naciśnięciu przycisku Oblicz koszt aplikacja powinna obliczyć całkowity koszt pobytu.

Przykład:
Imię i nazwisko: Jan Kowalski
Data przyjazdu: 15.10.2026
Liczba nocy: 3
Liczba osób: 2
Pokój: Pokój dwuosobowy
Śniadanie: TAK
Parking: TAK
Koszt pokoju: 3 × 300 zł = 900 zł
Śniadanie: 3 × 2 × 40 zł = 240 zł
Parking: 3 × 30 zł = 90 zł
Łącznie: 1230 zł
W podsumowaniu wyświetl imię i nazwisko klienta, datę przyjazdu, wybrany rodzaj pokoju, liczbę nocy, liczbę osób oraz całkowity koszt rezerwacji.

Dodatkowe wymagania:
- użytkownik nie może wybrać daty przyjazdu wcześniejszej niż dzisiejsza,
- przed wykonaniem obliczeń sprawdź, czy użytkownik podał imię i nazwisko oraz wybrał rodzaj pokoju,
- jeśli dane są niepoprawne lub niekompletne, wyświetl odpowiedni komunikat.

Dla chętnych: dodaj Slider pozwalający ustawić rabat od 0% do 20%. Aktualna wartość rabatu powinna być wyświetlana za pomocą Label i bindingu. Rabat należy uwzględnić w końcowej cenie rezerwacji.

*/

using Java.Util;

namespace HotelBookingMauiApp;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();

        DataPicker.MinimumDate = DateTime.Today;
        DataPicker.Date = DateTime.Today;
    }
    private async void ObliczButton_Clicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(ImieEntry.Text))
        {
            await DisplayAlert(
                "Błąd",
                "Podaj imię i nazwisko.",
                "OK");

            return;
        }
        if (string.IsNullOrWhiteSpace(EmailEntry.Text))
        {
            await DisplayAlert(
                "Błąd",
                "Podaj adres e-mail.",
                "OK");

            return;
        }
        if (DataPicker.Date < DateTime.Today)
        {
            await DisplayAlert(
                "Błąd",
                "Data przyjazdu nie może być wcześniejsza niż dzisiejsza.",
                "OK");

            return;
        }


        if (PokojPicker.SelectedIndex == -1)
        {
            await DisplayAlert(
                "Błąd",
                "Wybierz rodzaj pokoju.",
                "OK");

            return;
        }
        string imieNazwisko = ImieEntry.Text;
        string email = EmailEntry.Text;

        DateTime dataPrzyjazdu = DataPicker.Date;

        int liczbaNocy = (int)NocStepper.Value;
        int liczbaOsob = (int)OsobyStepper.Value;

        string pokoj = PokojPicker.SelectedItem.ToString();

        bool sniadanie = SniadanieSwitch.IsToggled;
        bool parking = ParkingCheckBox.IsChecked;

        double rabat = RabatSlider.Value;


        double cenaPokoju = 0;
        if (pokoj == "Pokój jednoosobowy")
        {
            cenaPokoju = 200;
        }
        else if (pokoj == "Pokój dwuosobowy")
        {
            cenaPokoju = 300;
        }
        else if (pokoj == "Apartament")
        {
            cenaPokoju = 550;
        }

        double kosztPokoju = cenaPokoju * liczbaNocy;
        double kosztSniadania = 0;
        if (sniadanie)
        {
            kosztSniadania = 40 * liczbaOsob * liczbaNocy;
        }
        double kosztParkingu = 0;

        if (parking)
        {
            kosztParkingu = 30 * liczbaNocy;
        }
        double suma = kosztPokoju
                    + kosztSniadania
                    + kosztParkingu;


        double kwotaRabatu = suma * rabat / 100;

        double cenaKoncowa = suma - kwotaRabatu;


        WynikLabel.Text =
            "PODSUMOWANIE REZERWACJI\n\n" +

            $"Imię i nazwisko: {imieNazwisko}\n" +
            $"E-mail: {email}\n" +
            $"Data przyjazdu: {dataPrzyjazdu:dd.MM.yyyy}\n" +
            $"Rodzaj pokoju: {pokoj}\n" +
            $"Liczba nocy: {liczbaNocy}\n" +
            $"Liczba osób: {liczbaOsob}\n" +

            $"Śniadanie: {(sniadanie ? "TAK" : "NIE")}\n" +
            $"Parking: {(parking ? "TAK" : "NIE")}\n\n" +

            $"Koszt pokoju: {kosztPokoju:0.00} zł\n" +
            $"Koszt śniadania: {kosztSniadania:0.00} zł\n" +
            $"Koszt parkingu: {kosztParkingu:0.00} zł\n" +

            $"Rabat: {rabat:0}%\n" +
            $"Kwota rabatu: {kwotaRabatu:0.00} zł\n\n" +

            $"CAŁKOWITY KOSZT: {cenaKoncowa:0.00} zł";
    }
}
