using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CartaoCredito.Application.DTOs
{
    public class CartaoDto
    {
        public long NumeroCartao { get; set; }
        public string Validade { get; set; }
        public int Codigo { get; set; }
        public string Bandeira { get; set; }
        public Guid ClienteId { get; set; }
        public DateTime DtCadastro { get; set; }
        public decimal Limite { get; set; }

    }
}
