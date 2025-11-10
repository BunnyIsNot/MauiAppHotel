using MauiAppHotel.Models;

namespace MauiAppHotel.Views
{
    public partial class HospedagemContratada : ContentPage
    {
        public HospedagemContratada(Quarto quarto, int adultos, int criancas, DateTime checkin, DateTime checkout, int dias)
        {
            InitializeComponent();

            lblQuarto.Text = quarto.Descricao;
            lblAdultos.Text = adultos.ToString();
            lblCriancas.Text = criancas.ToString();
            lblCheckin.Text = checkin.ToString("dd/MM/yyyy");
            lblCheckout.Text = checkout.ToString("dd/MM/yyyy");
            lblEstadia.Text = dias.ToString();

            double total = (adultos * quarto.ValorDiariaAdulto + criancas * quarto.ValorDiariaCrianca) * dias;
            lblTotal.Text = $"R$ {total:F2}";
        }

        private async void Button_Clicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new Sucesso());
        }
    }
}

