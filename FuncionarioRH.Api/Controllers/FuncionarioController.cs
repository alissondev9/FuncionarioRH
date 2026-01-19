using FuncionarioRH.Api.Data;
using FuncionarioRH.Api.Models;
using FuncionarioRH.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FuncionarioRH.Api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class FuncionarioController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IFuncionarioLogService _logService;

        public FuncionarioController(AppDbContext context, IFuncionarioLogService logService)
        {
            _context = context;
            _logService = logService;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var funcionario = await _context.Funcionarios.FindAsync(id);
            if (funcionario == null) return NotFound();
            return Ok(funcionario);
        }

        [HttpPost]
        public async Task<IActionResult> Post(Funcionario funcionario)
        {
            _context.Funcionarios.Add(funcionario);
            await _context.SaveChangesAsync();

            await _logService.RegistrarLogAsync(funcionario, TipoAcao.Criacao);

            return CreatedAtAction(nameof(Get), new { id = funcionario.Id }, funcionario);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, Funcionario funcionario)
        {
            if (id != funcionario.Id) return BadRequest();

            _context.Entry(funcionario).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            await _logService.RegistrarLogAsync(funcionario, TipoAcao.Atualizacao);

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var funcionario = await _context.Funcionarios.FindAsync(id);
            if (funcionario == null) return NotFound();

            _context.Funcionarios.Remove(funcionario);
            await _context.SaveChangesAsync();

            await _logService.RegistrarLogAsync(funcionario, TipoAcao.Exclusao);

            return NoContent();
        }
    }
}
