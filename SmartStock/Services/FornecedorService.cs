using Microsoft.EntityFrameworkCore;
using SmartStock.Data;
using SmartStock.Models;

namespace SmartStock.Services
{
    public class FornecedorService
    {
        private readonly DataContext _context;

        public FornecedorService(DataContext context)
        {
            _context = context;
        }

        public async Task<List<FornecedorDTO>> GetAll() //Lista todos os fornecedores
        {
            return await _context.Fornecedores
                .Select(x => new FornecedorDTO
                {
                    Id = x.Id,
                    Nome = x.Nome,
                    Cnpj = x.Cnpj
                })
                .ToListAsync();
        }

        public async Task<FornecedorDTO?> GetById(int id) //Lista fornecedor por ID
        {
            var fornecedor = await _context.Fornecedores.FindAsync(id);
            if (fornecedor == null) return null;

            return new FornecedorDTO
            {
                Id = fornecedor.Id,
                Nome = fornecedor.Nome,
                Cnpj = fornecedor.Cnpj
            };
        }

        public async Task<FornecedorDTO> Create(FornecedorCreateDTO dto) //Cria um fornecedor
        {
            var fornecedor = new Fornecedor
            {
                Nome = dto.Nome,
                Cnpj = dto.Cnpj
            };

            await _context.AddAsync(fornecedor);
            await _context.SaveChangesAsync();

            return new FornecedorDTO
            {
                Id = fornecedor.Id,
                Nome = fornecedor.Nome,
                Cnpj = fornecedor.Cnpj
            };
        }

        public async Task<FornecedorDTO?> Update(int id, FornecedorUpdateDTO dto) //Atualiza um fornecedor com base no ID
        {
            var fornecedor = await _context.Fornecedores.FindAsync(id);
            if (fornecedor == null) return null;

            fornecedor.Nome = dto.Nome;
            fornecedor.Cnpj = dto.Cnpj;

            await _context.SaveChangesAsync();

            return new FornecedorDTO
            {
                Id = fornecedor.Id,
                Nome = fornecedor.Nome,
                Cnpj = fornecedor.Cnpj
            };
        }

        public async Task<bool> Delete(int id) //Exclui um fornecedor com base no ID
        {
            var fornecedor = await _context.Fornecedores.FindAsync(id);
            if (fornecedor == null) return false;

            _context.Remove(fornecedor);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
