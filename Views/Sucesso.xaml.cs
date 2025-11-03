namespace MauiAppHotel.Views
{
    public partial class Sucesso : ContentPage
    {
        public Sucesso()
        {
            InitializeComponent();
        }

        private async void Voltar_Clicked(object sender, EventArgs e)
        {
            // Volta para a tela principal (Contratação de hospedagem)
            await Navigation.PopToRootAsync();
        }
    }
}
