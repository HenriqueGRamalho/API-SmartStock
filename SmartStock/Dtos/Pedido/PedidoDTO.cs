public class PedidoDTO
{
    public int Id { get; set; }
    public decimal Total { get; set; }
    public string Status { get; set; }
    public DateTime Data { get; set; }

    public List<PedidoItemDTO> Itens { get; set; }
}
