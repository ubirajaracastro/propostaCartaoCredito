namespace PropostaCredito.Domain
{
    public class PropostaCredito
    {
        public int Id { get; set; }
        public Guid ClienteId { get; set; }
        public Guid PropostaId { get; private set; } = Guid.NewGuid();
        public string Status { get; set; }      

        public PropostaCredito()
        {
            
        }
        public PropostaCredito(Guid clienteId, Guid propostaId,string status)
        {
            ClienteId = clienteId;
            PropostaId = propostaId;
            Status= status;
           
        }
        
        

    }
}