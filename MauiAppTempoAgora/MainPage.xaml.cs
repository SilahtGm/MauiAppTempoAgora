using MauiAppTempoAgora.Models;
using MauiAppTempoAgora.Services;

namespace MauiAppTempoAgora
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        private async void Button_Clicked(object sender, EventArgs e)
        {

            // 1. Verificação de Conexão com Internet
            NetworkAccess accessType = Connectivity.Current.NetworkAccess;

            if (accessType != NetworkAccess.Internet)
            {
                await DisplayAlert("Sem Conexão", "Você precisa estar conectado à internet para buscar a previsão.", "OK");
                return;
            }

            try
            {
                if (!string.IsNullOrEmpty(txt_cidade.Text))
                {
                    // Limpa o label antes de começar para dar feedback ao usuário
                    lbl_res.Text = "Buscando...";

                    Tempo? t = await DataService.GetPrevisao(txt_cidade.Text);

                    if (t != null)
                    {

                        // Converte a visibilidade de metros para quilômetros
                        t.visibility = t.visibility / 1000;


                        string dados_previsao = "";

                        dados_previsao = $"Latitude: {t.lat} \n" +
                                         $"Longitude: {t.lon} \n" +
                                         $"Nascer do Sol: {t.sunrise} \n" +
                                         $"Por do Sol: {t.sunset} \n" +
                                         $"Temp Máx: {t.temp_max} \n" +
                                         $"Temp Min: {t.temp_min} \n" +
                                         $"Descrição: {t.description} \n" +
                                         $"Velocidade do vento: {t.speed} \n" +
                                         $"Visibilidade: {t.visibility}km";

                        lbl_res.Text = dados_previsao;

                    }
                    else
                    {

                        lbl_res.Text = "Sem dados de Previsão";
                    }

                }
                else
                {
                    await DisplayAlert("Atenção", "Por favor, digite o nome de uma cidade.", "OK");
                }

            }
            catch (Exception ex)
            {
                // Aqui o erro de "Cidade não encontrada" que lançamos no Service será capturado
                await DisplayAlert("Ops", ex.Message, "OK");
                lbl_res.Text = "Erro na consulta.";
            }
        }
    }

}