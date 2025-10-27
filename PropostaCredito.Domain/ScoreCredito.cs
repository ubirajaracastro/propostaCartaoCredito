namespace PropostaCredito.Domain
{
    public class AvaliacaoCredito
    {
        public int Score { get; set; }

        public List<CartaoCredito> IniciarProposta()
        {
            calcularCore();

            var cartoes = new List<CartaoCredito>();

            if (Score >= 0 && Score <= 100)
            {
                cartoes.Add(new CartaoCredito { Limite = 0, Aprovado = false });
                
            }

            else if (Score >= 101 && Score <= 500)
            {
                cartoes.Add(new CartaoCredito { Limite = 1000,Aprovado=true });
            }
            else if (Score >= 501 && Score <= 1000)
            {
                cartoes.Add(new CartaoCredito { Limite = 5000, Aprovado = true });
                cartoes.Add(new CartaoCredito { Limite = 5000, Aprovado = true });
            }

            return cartoes;
        }


        private void calcularCore()
        {
            // esse método simula analise de score com base em informações de um motor perfil do cliente

            var random = new Random();
            this.Score = random.Next(0, 1000);
           
        }


    }



    public class CartaoCredito
    {
        public bool Aprovado{ get; set; }
        public decimal Limite { get; set; }
    }
}
