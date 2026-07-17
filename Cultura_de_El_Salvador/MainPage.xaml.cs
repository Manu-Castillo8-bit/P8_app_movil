namespace Cultura_de_El_Salvador
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        private void OnCounterClicked(object? sender, EventArgs e)
        {
            Navigation.PushAsync(new leyendas());
        }

        private void btn_platillos_Clicked(object sender, EventArgs e)
        {
            Navigation.PushAsync(new platillos());
        }

        private void btn_valores_Clicked(object sender, EventArgs e)
        {
            Navigation.PushAsync(new valores());
        }

        private void btn_festividades_Clicked(object sender, EventArgs e)
        {
            Navigation.PushAsync(new tradiciones());
        }
    }
}
