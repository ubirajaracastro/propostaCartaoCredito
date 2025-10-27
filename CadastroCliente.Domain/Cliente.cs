using System.ComponentModel.DataAnnotations.Schema;

namespace CadastroCliente.Domain
{
    public class Cliente
    {
        public Guid Id { get; private set; } = Guid.NewGuid();
        public string Nome { get; private set; }
        public string CPF { get; private set; }
        public string Email { get; private set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal ValorRenda { get; set; }

        public Cliente()
        {
            
        }
        public Cliente(string nome, string cpf, string email, decimal valorRenda)
        {
            Nome = nome;
            CPF = cpf;
            Email = email;
            ValorRenda = valorRenda;
        }

    }
}