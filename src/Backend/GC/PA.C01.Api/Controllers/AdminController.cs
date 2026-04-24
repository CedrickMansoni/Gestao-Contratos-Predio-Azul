using GC.PA.C03.Aplicacao.CasosUso.FuncionarioUseCase.Command;
using GC.PA.C03.Aplicacao.CasosUso.FuncionarioUseCase.DTOs;
using GC.PA.C03.Aplicacao.CasosUso.FuncionarioUseCase.Queries;
using GC.PA.C03.Aplicacao.CasosUso.InquilinoUseCase.Command;
using GC.PA.C03.Aplicacao.CasosUso.InquilinoUseCase.DTOs;
using GC.PA.C03.Aplicacao.CasosUso.InquilinoUseCase.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GC.PA.C01.Api.Controllers;

[ApiController]
[Authorize(Roles = "Admin")]
[Route("api/[controller]")]
public class AdminController(
    CadastrarFuncionario cadastrarFuncionario,
    ActualizarFuncionario actualizarFuncionario,
    RemoverFuncionario removerFuncionario,
    PesquisarPorIdFuncionario pesquisarPorIdFuncionario,
    PesquisarPorTextoFuncionario pesquisarPorTextoFuncionario,
    PesquisarTodosFuncionario pesquisarTodosFuncionario,
    CadastrarInquilino cadastrarInquilino,
    ActualizarInquilino actualizarInquilino,
    RemoverInquilino removerInquilino,
    PesquisarPorIdInquilino pesquisarPorIdInquilino,
    PesquisarPorTextoInquilino pesquisarPorTextoInquilino,
    PesquisarTodosInquilino pesquisarTodosInquilino) : ControllerBase
{
    // ─── Funcionario ────────────────────────────────────────────────

    [HttpPost("funcionario")]
    public async Task<IActionResult> CadastrarFuncionario([FromBody] CadastrarFuncionarioDTO dto)
    {
        if (!ModelState.IsValid) return StatusCode(400, ModelState);
        var (dados, mensagem, codigo) = await cadastrarFuncionario.Executar(dto);
        return StatusCode(codigo, new { dados, mensagem, codigo });
    }

    [HttpPut("funcionario/{id:int}")]
    public async Task<IActionResult> ActualizarFuncionario(int id, [FromBody] ActualizarFuncionarioDTO dto)
    {
        if (!ModelState.IsValid) return StatusCode(400, ModelState);
        var (dados, mensagem, codigo) = await actualizarFuncionario.Executar(id, dto);
        return StatusCode(codigo, new { dados, mensagem, codigo });
    }

    [HttpDelete("funcionario/{id:int}")]
    public async Task<IActionResult> RemoverFuncionario(int id)
    {
        var (mensagem, codigo) = await removerFuncionario.Executar(id);
        return StatusCode(codigo, new { mensagem, codigo });
    }

    [HttpGet("funcionario/{id:int}")]
    public async Task<IActionResult> PesquisarPorIdFuncionario(int id)
    {
        var (dados, mensagem, codigo) = await pesquisarPorIdFuncionario.Executar(id);
        return StatusCode(codigo, new { dados, mensagem, codigo });
    }

    [HttpGet("funcionario/pesquisar/{texto}")]
    public async Task<IActionResult> PesquisarPorTextoFuncionario(string texto, [FromQuery] int pagina = 1, [FromQuery] int quantidade = 20)
    {
        var (dados, mensagem, codigo) = await pesquisarPorTextoFuncionario.Executar(texto, pagina, quantidade);
        return StatusCode(codigo, new { dados, mensagem, codigo });
    }

    [HttpGet("funcionario")]
    public async Task<IActionResult> PesquisarTodosFuncionario([FromQuery] int pagina = 1, [FromQuery] int quantidade = 20)
    {
        var (dados, mensagem, codigo) = await pesquisarTodosFuncionario.Executar(pagina, quantidade);
        return StatusCode(codigo, new { dados, mensagem, codigo });
    }

    // ─── Inquilino ──────────────────────────────────────────────────

    [HttpPost("inquilino")]
    public async Task<IActionResult> CadastrarInquilino([FromBody] CadastrarInquilinoDTO dto)
    {
        if (!ModelState.IsValid) return StatusCode(400, ModelState);
        var (dados, mensagem, codigo) = await cadastrarInquilino.Executar(dto);
        return StatusCode(codigo, new { dados, mensagem, codigo });
    }

    [HttpPut("inquilino/{id:int}")]
    public async Task<IActionResult> ActualizarInquilino(int id, [FromBody] ActualizarInquilinoDTO dto)
    {
        if (!ModelState.IsValid) return StatusCode(400, ModelState);
        var (dados, mensagem, codigo) = await actualizarInquilino.Executar(id, dto);
        return StatusCode(codigo, new { dados, mensagem, codigo });
    }

    [HttpDelete("inquilino/{id:int}")]
    public async Task<IActionResult> RemoverInquilino(int id)
    {
        var (mensagem, codigo) = await removerInquilino.Executar(id);
        return StatusCode(codigo, new { mensagem, codigo });
    }

    [HttpGet("inquilino/{id:int}")]
    public async Task<IActionResult> PesquisarPorIdInquilino(int id)
    {
        var (dados, mensagem, codigo) = await pesquisarPorIdInquilino.Executar(id);
        return StatusCode(codigo, new { dados, mensagem, codigo });
    }

    [HttpGet("inquilino/pesquisar/{texto}")]
    public async Task<IActionResult> PesquisarPorTextoInquilino(string texto, [FromQuery] int pagina = 1, [FromQuery] int quantidade = 20)
    {
        var (dados, mensagem, codigo) = await pesquisarPorTextoInquilino.Executar(texto, pagina, quantidade);
        return StatusCode(codigo, new { dados, mensagem, codigo });
    }

    [HttpGet("inquilino")]
    public async Task<IActionResult> PesquisarTodosInquilino([FromQuery] int pagina = 1, [FromQuery] int quantidade = 20)
    {
        var (dados, mensagem, codigo) = await pesquisarTodosInquilino.Executar(pagina, quantidade);
        return StatusCode(codigo, new { dados, mensagem, codigo });
    }
}
