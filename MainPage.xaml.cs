namespace AppJogoDaVelha
{
    public partial class MainPage : ContentPage
    {
        string vez = "X";
        Random rnd = new Random(); 
        public MainPage()
        {
            InitializeComponent();
        }

        private void Button_Clicked(object sender, EventArgs e)
        {
            Button btn = (Button)sender;

            btn.IsEnabled = false;

            if (vez == "X")
            {
                btn.Text = "X";
                vez = "O";
            }
            else
            {
                btn.Text = "O";
                vez = "X";
            }

            VerificarVencedor();

            if (vez == "O")
            {
                JogadaIA();
                VerificarVencedor();
                vez = "X";
            }
        }

        void VerificarVencedor()
        {
            if (btn10.Text == "X" && btn11.Text == "X" && btn12.Text == "X")
                Fim("X ganhou!");
            if (btn20.Text == "X" && btn21.Text == "X" && btn22.Text == "X")
                Fim("X ganhou!");
            if (btn30.Text == "X" && btn31.Text == "X" && btn32.Text == "X")
                Fim("X ganhou!");

            if (btn10.Text == "O" && btn11.Text == "O" && btn12.Text == "O")
                Fim("O ganhou!");
            if (btn20.Text == "O" && btn21.Text == "O" && btn22.Text == "O")
                Fim("O ganhou!");
            if (btn30.Text == "O" && btn31.Text == "O" && btn32.Text == "O")
                Fim("O ganhou!");

            if (btn10.Text == "X" && btn20.Text == "X" && btn30.Text == "X")
                Fim("X ganhou!");
            if (btn11.Text == "X" && btn21.Text == "X" && btn31.Text == "X")
                Fim("X ganhou!");
            if (btn12.Text == "X" && btn22.Text == "X" && btn32.Text == "X")
                Fim("X ganhou!");

            if (btn10.Text == "O" && btn20.Text == "O" && btn30.Text == "O")
                Fim("O ganhou!");
            if (btn11.Text == "O" && btn21.Text == "O" && btn31.Text == "O")
                Fim("O ganhou!");
            if (btn12.Text == "O" && btn22.Text == "O" && btn32.Text == "O")
                Fim("O ganhou!");

            if (btn10.Text == "X" && btn21.Text == "X" && btn32.Text == "X")
                Fim("X ganhou!");
            if (btn12.Text == "X" && btn21.Text == "X" && btn30.Text == "X")
                Fim("X ganhou!");

            if (btn10.Text == "O" && btn21.Text == "O" && btn32.Text == "O")
                Fim("O ganhou!");
            if (btn12.Text == "O" && btn21.Text == "O" && btn30.Text == "O")
                Fim("O ganhou!");

            if (btn10.Text != "" && btn11.Text != "" && btn12.Text != "" &&
                btn20.Text != "" && btn21.Text != "" && btn22.Text != "" &&
                btn30.Text != "" && btn31.Text != "" && btn32.Text != "")
            {
                Fim("Deu velha!");
            }
        }

        void JogadaIA()
        {
            Button[] botoes = { btn10, btn11, btn12, btn20, btn21, btn22, btn30, btn31, btn32 };

            var livres = botoes.Where(b => b.Text == "").ToList();

            if (livres.Count > 0)
            {
                int i = rnd.Next(livres.Count);
                livres[i].Text = "O";
                livres[i].IsEnabled = false;
            }
        }

        async void Fim(string msg)
        {
            await DisplayAlert("Fim do jogo", msg, "Ok");
            Zerar();
        }

        void Zerar()
        {
            btn10.Text = "";
            btn11.Text = "";
            btn12.Text = "";
            btn20.Text = "";
            btn21.Text = "";
            btn22.Text = "";
            btn30.Text = "";
            btn31.Text = "";
            btn32.Text = "";

            btn10.IsEnabled = true;
            btn11.IsEnabled = true;
            btn12.IsEnabled = true;

            btn20.IsEnabled = true;
            btn21.IsEnabled = true;
            btn22.IsEnabled = true;

            btn30.IsEnabled = true;
            btn31.IsEnabled = true;
            btn32.IsEnabled = true;
        }
       
    }
}
