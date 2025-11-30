using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartStock.Data;
using SmartStock.Models;

namespace SmartStock.Services
{
    public class ProdutoService
    {
        private readonly DataContext _context;

        public ProdutoService(DataContext context)
        {
            _context = context;
        }


        public async Task<List<ProdutoDTO>> GetAll() //Lista todos os produtos
        {
            return await _context.Produtos
                .Include(p => p.Fornecedor)
                .Select(p => new ProdutoDTO
                {
                    Id = p.Id,
                    Nome = p.Nome,
                    Preco = p.Preco,
                    Fornecedor = new FornecedorDTO
                    {
                        Id = p.Fornecedor.Id,
                        Nome = p.Fornecedor.Nome,
                        Cnpj = p.Fornecedor.Cnpj,
                    }
                }).ToListAsync();
        }
        public async Task<ProdutoDTO?> GetById(int id) //Lista produto por ID
        {
            var produto = await _context.Produtos
                .Include(produto => produto.Fornecedor)
                .FirstOrDefaultAsync(p => p.Id == id);
            if (produto == null) return null;

            return new ProdutoDTO
            {
                Id = produto.Id,
                Nome = produto.Nome,
                Preco = produto.Preco,
                Fornecedor = new FornecedorDTO
                {
                    Id = produto.Fornecedor.Id,
                    Nome = produto.Fornecedor.Nome,
                    Cnpj = produto.Fornecedor.Cnpj
                }
            };
        }

        public async Task<ProdutoDTO?> Create(ProdutoCreateDTO dto) //Cria Produto
        {
            var produto = new Produto
            {
                Nome = dto.Nome,
                Preco = dto.Preco,
                FornecedorId = dto.FornecedorId
            };

            _context.Add(produto);
            await _context.SaveChangesAsync();

            return new ProdutoDTO
            {
                Id = produto.Id,
                Nome = produto.Nome,
                Preco = produto.Preco,

            };
        }

        public async Task<ProdutoDTO?> Update(int id, ProdutoUpdateDTO dto) //Atualiza um produto com base no ID
        {
            var produto = await _context.Produtos.FindAsync(id);
            if (produto == null) return null;

            produto.Nome = dto.Nome;
            produto.Preco = dto.Preco;

            await _context.SaveChangesAsync();

            return new ProdutoDTO
            {
                Id = produto.Id,
                Nome = produto.Nome,
                Preco = produto.Preco,
            };
        }

        public async Task<bool> Delete(int id) //Exclui um produto com base no ID
        {
            var produto = await _context.Produtos.FindAsync(id);
            if (produto == null) return false;

            _context.Remove(produto);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}

