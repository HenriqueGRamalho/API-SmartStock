namespace SmartStock.Models
{
    public class Pedido
    {
        public int Id { get; set; }

        public decimal Total { get; set; }

        public string Status { get; set; }

        public DateTime Data { get; set; } = DateTime.UtcNow;

        // Relacionamento 1-N: Pedido → PedidoItem
        public ICollection<PedidoItem> Itens { get; set; } = new List<PedidoItem>();
    }

}
