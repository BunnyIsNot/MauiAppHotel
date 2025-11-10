using System;
using Microsoft.Maui.Controls;

namespace MauiAppHotel.Views
{
    public partial class Inicio : ContentPage
    {
        public Inicio()
        {
            InitializeComponent();
        }

        private async void IrParaContratacao(object sender, EventArgs e)
        {
            var botao = sender as Button;
            try
            {
                // animação de clique (em código para evitar XAML unsupported)
                await botao.ScaleTo(0.95, 80, Easing.CubicIn);
                await botao.ScaleTo(1.0, 80, Easing.CubicOut);
            }
            catch { /* se a animação falhar, segue em frente */ }

            await Navigation.PushAsync(new ContratacaoHospedagem());

        }
    }
}


