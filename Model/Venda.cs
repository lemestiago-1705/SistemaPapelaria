using System;
using System.Collections.Generic;

namespace SistemaPapelaria.Model
{
    public class Venda
    {
        public int Id { get; set; }
        public DateTime DataVenda { get; set; }
        public decimal ValorTotal { get; set; }
        public int ClienteId { get; set; }
        public string ClienteNome { get; set; }
        public int UsuarioId { get; set; }
        public string UsuarioNome { get; set; }
        public List<ItemVenda> Itens { get; set; } = new List<ItemVenda>();
    }
}