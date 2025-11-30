using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartStock.Data;
using SmartStock.Models;
using SmartStock.Services;


namespace SmartStock.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FornecedorController : ControllerBase
    {
        private readonly FornecedorService _fornecedorService;

        public FornecedorController(FornecedorService fornecedorService)
        {
            _fornecedorService = fornecedorService;
        }


        [HttpGet]
        public async Task<ActionResult<IEnumerable<FornecedorDTO>>> GetAll()
        {
            var fornecedores = await _fornecedorService.GetAll();
            return Ok(fornecedores);
        }


        [HttpGet("{id}")]
        public async Task<ActionResult<FornecedorDTO>> GetById(int id)
        {
            var fornecedor = await _fornecedorService.GetById(id);
            if (fornecedor == null) return NotFound();
            return Ok(fornecedor);
        }


        [HttpPost]
        public async Task<ActionResult<FornecedorDTO>> Create(FornecedorCreateDTO dto)
        {
            var fornecedor = await _fornecedorService.Create(dto);
            return CreatedAtAction(nameof(GetById), new { id = fornecedor.Id }, fornecedor);
        }


        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, FornecedorUpdateDTO dto)
        {
            var updated = await _fornecedorService.Update(id, dto);
            if (updated == null) return NotFound();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var deleted = await _fornecedorService.Delete(id);
            if (!deleted) return NotFound();
            return NoContent();
        }

    }
}
