using Microsoft.EntityFrameworkCore;
using SmartStock.Data;
using SmartStock.Models;

namespace SmartStock.Services
{
    public class PedidoService
    {
        private readonly DataContext _context;

        public PedidoService(DataContext context)
        {
            _context = context;
        }

        public async Task<List<PedidoDTO>> GetAll() //Lista todos os pedidos
        {
            return await _context.Pedidos
                .Include(x => x.Itens)
                .ThenInclude(i => i.Produto)
                .Select(x => new PedidoDTO
                {
                    Id = x.Id,
                    Status = x.Status,
                    Data = x.Data,
                    Total = x.Total,
                    Itens = x.Itens.Select(i => new PedidoItemDTO
                    {
                        Id = i.Id,
                        ProdutoId = i.ProdutoId,
                        ProdutoNome = i.Produto.Nome,
                        Quantidade = i.Quantidade,
                        PrecoUnitario = i.PrecoUnitario,
                        Subtotal = i.Subtotal,
                    }).ToList()
                })
                .ToListAsync();
        }

        public async Task<PedidoDTO?> GetById(int id) //Lista um pedido pelo ID
        {
            var pedido = await _context.Pedidos
                .Include(x => x.Itens)
                .ThenInclude(i => i.Produto)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (pedido == null) return null;

            return new PedidoDTO
            {
                Id = pedido.Id,
                Status = pedido.Status,
                Data = pedido.Data,
                Total = pedido.Total,
                Itens = pedido.Itens.Select(i => new PedidoItemDTO
                {
                    Id = i.Id,
                    ProdutoId = i.ProdutoId,
                    ProdutoNome = i.Produto.Nome,
                    Quantidade = i.Quantidade,
                    PrecoUnitario = i.PrecoUnitario,
                    Subtotal = i.Subtotal,
                }).ToList()
            };
        }

        public async Task<PedidoDTO> Create(PedidoCreateDTO dto) //Cria um pedido
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            if (dto.Itens == null || !dto.Itens.Any())
                throw new Exception("O pedido deve conter pelo menos um item.");

            var pedido = new Pedido
            {
                Data = DateTime.Now,
                Status = "Novo",
                Itens = new List<PedidoItem>()
            };

            foreach (var item in dto.Itens)
            {
                var produto = await _context.Produtos.FindAsync(item.ProdutoId);
                if (produto == null)
                    throw new Exception($"Produto com ID {item.ProdutoId} não encontrado.");

                pedido.Itens.Add(new PedidoItem
                {
                    ProdutoId = item.ProdutoId,
                    Quantidade = item.Quantidade,
                    PrecoUnitario = produto.Preco
                });
            }

            pedido.Total = pedido.Itens.Sum(x => x.PrecoUnitario * x.Quantidade);

            await _context.Pedidos.AddAsync(pedido);
            await _context.SaveChangesAsync();

            // Busca o pedido criado e garante que não é null
            var pedidoDto = await GetById(pedido.Id);
            if (pedidoDto == null)
                throw new Exception("Erro ao recuperar o pedido criado.");

            return pedidoDto;
        }


        public async Task<bool> Delete(int id) //Exclui um pedido
        {
            var pedido = await _context.Pedidos.FindAsync(id);
            if (pedido == null) return false;

            _context.Remove(pedido);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
