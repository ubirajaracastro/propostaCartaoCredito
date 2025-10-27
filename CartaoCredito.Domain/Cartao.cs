namespace CartaoCredito.Domain
{
    public class Cartao
    {
        public int Id { get; set; }
        public long NumeroCartao { get; set; }
        public string Validade { get; set; }
        public int CodigoSeguranca { get; set; }
        public string Bandeira { get; set; }
        public Guid ClienteId { get; set; }
        public DateTime DtCadastro { get; set; }
        public decimal Limite { get; set; }

        public Cartao()
        {
            
        }
        public Cartao(long numerocartao, string validade, int codigoSeguranca, string bandeira, Guid clienteId,DateTime dtCadastro
            ,decimal limite)
        {
            NumeroCartao = numerocartao;
            Validade = validade;
            CodigoSeguranca = codigoSeguranca;
            Bandeira = bandeira;
            ClienteId = clienteId;
            DtCadastro = dtCadastro;
            Limite= limite;
               
        }

    }
}