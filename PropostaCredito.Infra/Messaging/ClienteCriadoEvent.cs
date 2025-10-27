namespace PropostaCredito.Infra.Messaging
{
    public class ClienteCriadoEvent
    {
        public Guid Id { get; set; }
        public string Nome { get; set; }
        public string CPF { get; set; }
        public string Email { get; set; }        
        public decimal ValorRenda { get; set; }
    }
}
