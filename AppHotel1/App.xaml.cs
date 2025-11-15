using AppHotel1.NovaPasta;

namespace AppHotel1
{
    public partial class App : Application
    {
        public List<Quarto> lista_quartos = new List<Quarto> 
        {
            new Quarto
            {
                Descricao = "Suíte Super Luxo",
                ValorDiarioAdulto = 110.00,
                VAlorDiariaCrianca = 55.00
            },
            new Quarto
            {
                Descricao = "Suíte Luxo",
                ValorDiarioAdulto = 80.00,
                VAlorDiariaCrianca = 40.00
            },
            new Quarto
            {
                Descricao = "Suíte Single",
                ValorDiarioAdulto = 50,
                VAlorDiariaCrianca = 25
            },
            new Quarto
            {
                Descricao = "Suíte Crise",
                ValorDiarioAdulto = 25,
                VAlorDiariaCrianca = 12.5
            }

        };

        public App()
        {
            InitializeComponent();

            MainPage = new NavigationPage(new Views.ContratacaoHospedagem());
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            var window = base.CreateWindow(activationState);

            window.Width = 400;
            window.Height = 600;

            return window;
        }
    }
}