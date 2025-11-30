namespace SmartStock.Models
{
    public class Fornecedor
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Cnpj { get; set; }

        public ICollection<Produto> Produtos { get; set; } = new List<Produto>();
    }
}
