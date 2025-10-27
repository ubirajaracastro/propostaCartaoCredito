using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PropostaCredito.Application.DTOs
{
    public class PropostaCreditoDto
    {
        public Guid ClienteId { get; set; }
        public Guid PropostaId { get; private set; } = Guid.NewGuid();
        public string Status { get; set; }
        public decimal LimiteAprovado { get; set; }


    }
}
