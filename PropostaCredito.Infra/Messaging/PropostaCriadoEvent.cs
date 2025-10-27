using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PropostaCredito.Infra.Messaging
{
    public class PropostaCriadoEvent
    {
        public int Id { get; set; }
        public Guid ClienteId { get; set; }
        public Guid PropostaId { get; set; }
        public string Status { get; set; }
    }
}
