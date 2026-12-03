namespace SistemaPapelaria.Model
{
    public class Produto
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public decimal Preco { get; set; }
        public int EstoqueAtual { get; set; }
        public int EstoqueMinimo { get; set; }
        public int CategoriaId { get; set; }
        public string CategoriaNome { get; set; }
    }
}