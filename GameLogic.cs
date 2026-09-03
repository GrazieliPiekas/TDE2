namespace DesafioMatematico;

public class Questao
{
    public string Texto { get; set; }
    public int Resposta { get; set; }
}

public class GameLogic
{
    private string operacao;
    private int minValor;
    private int maxValor;
    private Random random;
    private List<Questao> questoes;
    private int indexQuestao;
    private int pontoBase;

    public GameLogic()
    {
        random = new Random();
        questoes = new List<Questao>();
        indexQuestao = 0;
    }

    public void IniciarPartida(string operacaoSelecionada, string nivelSelecionado)
    {
        operacao = operacaoSelecionada;
        indexQuestao = 0;
        questoes.Clear();

        // Configurar intervalo baseado no nível
        switch (nivelSelecionado)
        {
            case "Fácil (1-10)":
                minValor = 1;
                maxValor = 10;
                pontoBase = 100;
                break;
            case "Médio (1-50)":
                minValor = 1;
                maxValor = 50;
                pontoBase = 200;
                break;
            case "Difícil (1-100)":
                minValor = 1;
                maxValor = 100;
                pontoBase = 300;
                break;
        }

        // Gerar 10 questões
        for (int i = 0; i < 10; i++)
        {
            questoes.Add(GerarQuestao());
        }
    }

    private Questao GerarQuestao()
    {
        int num1 = random.Next(minValor, maxValor + 1);
        int num2 = random.Next(minValor, maxValor + 1);

        return operacao switch
        {
            "Adição" => new Questao
            {
                Texto = $"{num1} + {num2} = ?",
                Resposta = num1 + num2
            },
            "Subtração" => new Questao
            {
                Texto = $"{num1} - {num2} = ?",
                Resposta = num1 - num2
            },
            "Multiplicação" => new Questao
            {
                Texto = $"{num1} × {num2} = ?",
                Resposta = num1 * num2
            },
            "Divisão" => new Questao
            {
                Texto = $"{num1 * num2} ÷ {num2} = ?",
                Resposta = num1
            },
            _ => new Questao { Texto = "0 + 0 = ?", Resposta = 0 }
        };
    }

    public Questao ProximaQuestao()
    {
        if (indexQuestao < questoes.Count)
        {
            return questoes[indexQuestao++];
        }
        return null;
    }

    public Questao QuestaoAtual()
    {
        if (indexQuestao > 0 && indexQuestao <= questoes.Count)
        {
            return questoes[indexQuestao - 1];
        }
        return null;
    }

    public int ObterPontoBase()
    {
        return pontoBase;
    }
}
