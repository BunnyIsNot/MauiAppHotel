using MauiAppHotel.Models;

namespace MauiAppHotel.Views;

public partial class ContratacaoHospedagem : ContentPage
{
    App PropriedadesApp;

    public ContratacaoHospedagem()
    {
        InitializeComponent();

        PropriedadesApp = (App)Application.Current;

        pck_quarto.ItemsSource = PropriedadesApp.lista_quartos;

        dtpck_checkin.MinimumDate = DateTime.Now;
        dtpck_checkin.MaximumDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month + 1, DateTime.Now.Day);

        dtpck_checkout.MinimumDate = dtpck_checkin.Date.AddDays(1);
        dtpck_checkout.MaximumDate = dtpck_checkin.Date.AddMonths(6);
    }

    private async void Button_Clicked(object sender, EventArgs e)
    {
        try
        {
            var quarto = (Quarto)pck_quarto.SelectedItem;
            int qtdAdultos = (int)stp_adultos.Value;
            int qtdCriancas = (int)stp_criancas.Value;

            DateTime checkin = dtpck_checkin.Date;
            DateTime checkout = dtpck_checkout.Date;

            if (quarto == null)
            {
                await DisplayAlert("Aviso", "Selecione uma suíte!", "OK");
                return;
            }

            if (checkout <= checkin)
            {
                await DisplayAlert("Aviso", "A data de check-out deve ser posterior ao check-in.", "OK");
                return;
            }

            int dias = (checkout - checkin).Days;

            await Navigation.PushAsync(new HospedagemContratada(quarto, qtdAdultos, qtdCriancas, checkin, checkout, dias));
        }
        catch (Exception ex)
        {
            await DisplayAlert("Ops", ex.Message, "OK");
        }
    }

    private void dtpck_checkin_DateSelected(object sender, DateChangedEventArgs e)
    {
        DatePicker elemento = sender as DatePicker;

        DateTime data_selecionada_checkin = elemento.Date;

        dtpck_checkout.MinimumDate = data_selecionada_checkin.AddDays(1);
        dtpck_checkout.MaximumDate = data_selecionada_checkin.AddMonths(6);
    }
}