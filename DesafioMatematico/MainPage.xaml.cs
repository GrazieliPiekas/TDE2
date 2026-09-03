namespace DesafioMatematico
{
    public partial class MainPage : ContentPage
    {
        const int TotalQuestoes = 10;
        const int TempoPorQuestao = 30;

        private GameLogic jogo = new GameLogic();
        private IDispatcherTimer timer;

        private int questaoAtual;
        private int tempoRestante;
        private int tempoTotal;
        private int acertos;
        private int pontuacao;

        public MainPage()
        {
            InitializeComponent();

            // um timer só, criado uma vez e reaproveitado em todas as questões
            timer = Dispatcher.CreateTimer();
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += Timer_Tick;
        }

        private async void btIniciar_Clicked(object sender, EventArgs e)
        {
            if (PickerOperacao.SelectedIndex == -1 || PickerNivel.SelectedIndex == -1)
            {
                await DisplayAlert("Aviso", "Selecione a operação e o nível!", "OK");
                return;
            }

            string operacao = PickerOperacao.SelectedItem.ToString();
            string nivel = PickerNivel.SelectedItem.ToString();

            jogo.IniciarPartida(operacao, nivel);

            questaoAtual = 1;
            tempoTotal = 0;
            acertos = 0;
            pontuacao = 0;

            TelaInicial.IsVisible = false;
            TelaResultados.IsVisible = false;
            TelaJogo.IsVisible = true;

            MostrarQuestao();
            timer.Start();
        }

        private void MostrarQuestao()
        {
            Questao q = jogo.ProximaQuestao();

            lbQuestao.Text = q.Texto;
            txResposta.Text = "";
            txResposta.IsEnabled = true;
            lbFeedback.Text = "";

            tempoRestante = TempoPorQuestao;
            lbTimer.Text = tempoRestante.ToString();
            lbTimer.TextColor = Colors.Green;

            AtualizarProgresso();
        }

        private void AtualizarProgresso()
        {
            lbProgresso.Text = $"Questão {questaoAtual} de {TotalQuestoes}";
            barraProgresso.Progress = (questaoAtual - 1) / (double)TotalQuestoes;
            lbPontuacao.Text = $"Pontuação: {pontuacao}";
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            tempoRestante--;
            lbTimer.Text = tempoRestante.ToString();

            // muda a cor quando falta pouco tempo
            if (tempoRestante <= 10)
                lbTimer.TextColor = Colors.Red;
            else
                lbTimer.TextColor = Colors.Green;

            if (tempoRestante <= 0)
            {
                timer.Stop();
                tempoTotal += TempoPorQuestao;

                Questao q = jogo.QuestaoAtual();
                txResposta.IsEnabled = false;
                lbFeedback.TextColor = Colors.Red;
                lbFeedback.Text = $"Tempo esgotado! Resposta correta: {q.Resposta}";

                PassarQuestao();
            }
        }

        private async void btConfirmar_Clicked(object sender, EventArgs e)
        {
            timer.Stop();

            if (String.IsNullOrWhiteSpace(txResposta.Text))
            {
                await DisplayAlert("Aviso", "Digite uma resposta!", "OK");
                timer.Start();
                return;
            }

            // só aceita número inteiro
            if (!int.TryParse(txResposta.Text.Trim(), out int resposta))
            {
                await DisplayAlert("Erro", "Digite apenas números!", "OK");
                txResposta.Text = "";
                timer.Start();
                return;
            }

            tempoTotal += TempoPorQuestao - tempoRestante;

            Questao q = jogo.QuestaoAtual();

            if (resposta == q.Resposta)
            {
                acertos++;
                // pontos do nível + bônus de 10 pontos por segundo que sobrou
                int pontos = jogo.ObterPontoBase() + (tempoRestante * 10);
                pontuacao += pontos;

                lbFeedback.TextColor = Colors.Green;
                lbFeedback.Text = $"Correto! +{pontos} pontos";
            }
            else
            {
                lbFeedback.TextColor = Colors.Red;
                lbFeedback.Text = $"Incorreto! Resposta correta: {q.Resposta}";
            }

            txResposta.IsEnabled = false;
            lbPontuacao.Text = $"Pontuação: {pontuacao}";

            PassarQuestao();
        }

        /// Espera 2 segundos para dar tempo de ler o feedback
        /// e então vai para a próxima questão ou para o resultado
        private async void PassarQuestao()
        {
            await Task.Delay(2000);

            questaoAtual++;

            if (questaoAtual > TotalQuestoes)
            {
                FinalizarPartida();
            }
            else
            {
                MostrarQuestao();
                timer.Start();
            }
        }

        private void FinalizarPartida()
        {
            timer.Stop();

            TelaJogo.IsVisible = false;
            TelaResultados.IsVisible = true;

            int percentual = acertos * 100 / TotalQuestoes;

            lbPontuacaoFinal.Text = $"Pontuação final: {pontuacao} pontos";
            lbAcertos.Text = $"Acertos: {acertos} de {TotalQuestoes} ({percentual}%)";
            lbTempo.Text = $"Tempo total: {tempoTotal} segundos";
            lbClassificacao.Text = "Classificação: " + Classificar();
        }

        private string Classificar()
        {
            if (acertos >= 9) return "Excelente!";
            if (acertos >= 7) return "Muito bom!";
            if (acertos >= 5) return "Bom";
            return "Pode melhorar";
        }

        private void btDesistir_Clicked(object sender, EventArgs e)
        {
            timer.Stop();
            txResposta.IsEnabled = true;

            TelaJogo.IsVisible = false;
            TelaInicial.IsVisible = true;
        }

        private void btJogarNovamente_Clicked(object sender, EventArgs e)
        {
            PickerOperacao.SelectedIndex = -1;
            PickerNivel.SelectedIndex = -1;

            TelaResultados.IsVisible = false;
            TelaInicial.IsVisible = true;
        }
    }
}
