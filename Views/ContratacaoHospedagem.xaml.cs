namespace MauiAppHotel.Views;

public partial class ContratacaoHospedagem : ContentPage
{
	public ContratacaoHospedagem()
    {
        InitializeComponent();

        // Adicionando opções de suítes ao Picker
        pck_quarto.Items.Add("Suíte Simples – Cama de solteiro, TV, Wi-Fi");
        pck_quarto.Items.Add("Suíte Casal – Cama de casal, frigobar, TV, Wi-Fi");
        pck_quarto.Items.Add("Suíte Família – Duas camas, ar-condicionado, varanda");
        pck_quarto.Items.Add("Suíte Luxo – Hidromassagem, vista para o mar, café incluso");
    }
    private async void Avancar_Clicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new Views.Sucesso());
    }
    private async void Sobre_Clicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new Views.Sobre());
    }
}