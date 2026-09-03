namespace DesafioMatematico
{
    public class Questao
    {
        public string Texto { get; set; } = "";
        public int Resposta { get; set; }
    }

    public class GameLogic
    {
        private Random random = new Random();
        private List<Questao> questoes = new List<Questao>();

        private string operacao = "";
        private int minValor;
        private int maxValor;
        private int pontoBase;
        private int indice;

        public void IniciarPartida(string operacaoSelecionada, string nivelSelecionado)
        {
            operacao = operacaoSelecionada;
            indice = 0;
            questoes.Clear();

            // cada nível muda a faixa dos números e quanto vale cada acerto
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

            for (int i = 0; i < 10; i++)
            {
                questoes.Add(GerarQuestao());
            }
        }

        private Questao GerarQuestao()
        {
            int a = random.Next(minValor, maxValor + 1);
            int b = random.Next(minValor, maxValor + 1);

            Questao q = new Questao();

            switch (operacao)
            {
                case "Adição":
                    q.Texto = $"{a} + {b} = ?";
                    q.Resposta = a + b;
                    break;

                case "Subtração":
                    q.Texto = $"{a} - {b} = ?";
                    q.Resposta = a - b;
                    break;

                case "Multiplicação":
                    q.Texto = $"{a} × {b} = ?";
                    q.Resposta = a * b;
                    break;

                case "Divisão":
                    // multiplica antes para a divisão sempre dar um resultado exato
                    q.Texto = $"{a * b} ÷ {b} = ?";
                    q.Resposta = a;
                    break;
            }

            return q;
        }

        public Questao ProximaQuestao()
        {
            return questoes[indice++];
        }

        public Questao QuestaoAtual()
        {
            return questoes[indice - 1];
        }

        public int ObterPontoBase()
        {
            return pontoBase;
        }
    }
}
