public class ProdutoDTO
{
    public int Id { get; set; }
    public string Nome { get; set; }
    public decimal Preco { get; set; }
    public FornecedorDTO Fornecedor { get; set; }
}

