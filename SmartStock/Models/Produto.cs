namespace SmartStock.Models
{
    public class Produto
    {
        public int Id { get; set; }

        public string Nome { get; set; }

        public decimal Preco { get; set; }
        public int FornecedorId { get; set; }
        public Fornecedor Fornecedor { get; set; } = null!;

        // Relacionamento: Produto pode aparecer em vários itens de pedido
        public ICollection<PedidoItem> PedidoItens { get; set; } = new List<PedidoItem>();
    }
}
