using System;

namespace SistemaPapelaria.Model
{
    public class MovimentacaoEstoque
    {
        public int Id { get; set; }
        public int ProdutoId { get; set; }
        public string ProdutoNome { get; set; }
        public string Tipo { get; set; }
        public int Quantidade { get; set; }
        public DateTime DataMovimento { get; set; }
    }
}