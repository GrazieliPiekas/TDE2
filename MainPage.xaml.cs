using System.Diagnostics;

namespace DesafioMatematico;

public partial class MainPage : ContentPage
{
    private GameLogic gameLogic;
    private IDispatcherTimer gameTimer;
    private int tempoRestante;
    private int questaoAtual;
    private int acertos;
    private int pontuacaoTotal;

    public MainPage()
    {
        InitializeComponent();
        gameLogic = new GameLogic();
    }

    private void OnIniciarJogoClicked(object sender, EventArgs e)
    {
        if (PickerOperacao.SelectedIndex == -1 || PickerNivel.SelectedIndex == -1)
        {
            DisplayAlert("Aviso", "Por favor, selecione a operação e o nível!", "OK");
            return;
        }

        string operacao = PickerOperacao.SelectedItem.ToString();
        string nivel = PickerNivel.SelectedItem.ToString();

        gameLogic.IniciarPartida(operacao, nivel);

        TelaInicial.IsVisible = false;
        TelaJogo.IsVisible = true;
        TelaResultados.IsVisible = false;

        questaoAtual = 1;
        acertos = 0;
        pontuacaoTotal = 0;
        tempoRestante = 30;

        ExibirProximaQuestao();
        IniciarTimer();
    }

    private void ExibirProximaQuestao()
    {
        Questao questao = gameLogic.ProximaQuestao();
        LabelQuestao.Text = questao.Texto;
        EntryResposta.Text = "";
        LabelFeedback.Text = "";
        tempoRestante = 30;
        AtualizarTimer();
    }

    private void IniciarTimer()
    {
        gameTimer = Dispatcher.CreateTimer();
        gameTimer.Interval = TimeSpan.FromSeconds(1);
        gameTimer.Tick += (sender, e) =>
        {
            tempoRestante--;

            if (tempoRestante <= 10)
            {
                LabelTimer.TextColor = Colors.Red;
            }

            LabelTimer.Text = tempoRestante.ToString();

            if (tempoRestante <= 0)
            {
                gameTimer.Stop();
                EntryResposta.IsEnabled = false;
                LabelFeedback.Text = "⏱️ Tempo esgotado!";
                LabelFeedback.TextColor = Colors.Red;
                MainThread.BeginInvokeOnMainThread(async () =>
                {
                    await Task.Delay(2000);
                    ProximaQuestaoOuResultados();
                });
            }
        };
        gameTimer.Start();
    }

    private void AtualizarTimer()
    {
        LabelTimer.Text = tempoRestante.ToString();
        LabelTimer.TextColor = Color.FromRgb(76, 175, 80); // Verde
    }

    private void OnConfirmarRespostaClicked(object sender, EventArgs e)
    {
        gameTimer.Stop();

        if (string.IsNullOrWhiteSpace(EntryResposta.Text))
        {
            DisplayAlert("Aviso", "Digite uma resposta!", "OK");
            gameTimer.Start();
            return;
        }

        if (!int.TryParse(EntryResposta.Text, out int respostausuario))
        {
            DisplayAlert("Erro", "Digite apenas números!", "OK");
            EntryResposta.Text = "";
            gameTimer.Start();
            return;
        }

        Questao questao = gameLogic.QuestaoAtual();
        bool acertou = respostausuario == questao.Resposta;

        if (acertou)
        {
            acertos++;
            int pontosQuestao = CalcularPontos(tempoRestante);
            pontuacaoTotal += pontosQuestao;
            LabelFeedback.Text = $"✓ Correto! +{pontosQuestao} pontos";
            LabelFeedback.TextColor = Colors.Green;
        }
        else
        {
            LabelFeedback.Text = $"✗ Incorreto! Resposta correta: {questao.Resposta}";
            LabelFeedback.TextColor = Colors.Red;
        }

        EntryResposta.IsEnabled = false;

        MainThread.BeginInvokeOnMainThread(async () =>
        {
            await Task.Delay(2000);
            ProximaQuestaoOuResultados();
        });
    }

    private void ProximaQuestaoOuResultados()
    {
        questaoAtual++;

        if (questaoAtual > 10)
        {
            FinalizarPartida();
        }
        else
        {
            EntryResposta.IsEnabled = true;
            LabelTimer.TextColor = Color.FromRgb(76, 175, 80);
            AtualizarProgresso();
            ExibirProximaQuestao();
            IniciarTimer();
        }
    }

    private void AtualizarProgresso()
    {
        double progresso = (questaoAtual - 1) / 10.0;
        BindingContext = new
        {
            ProgrestoTexto = $"Questão {questaoAtual - 1}/10",
            ProgressoValor = progresso,
            PontuacaoTexto = $"Pontuação: {pontuacaoTotal}"
        };
    }

    private void FinalizarPartida()
    {
        gameTimer.Stop();

        TelaJogo.IsVisible = false;
        TelaResultados.IsVisible = true;

        string classificacao = ObterClassificacao(pontuacaoTotal);
        string percentual = ((acertos / 10.0) * 100).ToString("F0");

        LabelPontuacaoFinal.Text = $"Pontuação Final: {pontuacaoTotal} pontos";
        LabelAcertos.Text = $"Acertos: {acertos}/10 ({percentual}%)";
        LabelTempo.Text = "Partida Concluída!";
        LabelClassificacao.Text = $"Classificação: {classificacao}";
    }

    private int CalcularPontos(int tempoRestante)
    {
        int pontoBase = gameLogic.ObterPontoBase();
        int bonus = tempoRestante * 10;
        return pontoBase + bonus;
    }

    private string ObterClassificacao(int pontuacao)
    {
        if (pontuacao >= 3000) return "⭐ Excelente!";
        if (pontuacao >= 2000) return "🌟 Muito Bom!";
        if (pontuacao >= 1000) return "👍 Bom!";
        return "💪 Pode melhorar!";
    }

    private void OnDesistirClicked(object sender, EventArgs e)
    {
        gameTimer.Stop();
        TelaJogo.IsVisible = false;
        TelaInicial.IsVisible = true;
    }

    private void OnJogarNovamenteClicked(object sender, EventArgs e)
    {
        PickerOperacao.SelectedIndex = -1;
        PickerNivel.SelectedIndex = -1;

        TelaResultados.IsVisible = false;
        TelaInicial.IsVisible = true;
    }
}
