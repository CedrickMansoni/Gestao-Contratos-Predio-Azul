using GC.PA.C03.Aplicacao.CasosUso.SolicitacaoUseCase.Command;
using GC.PA.C03.Aplicacao.CasosUso.SolicitacaoUseCase.DTOs;
using GC.PA.C03.Aplicacao.CasosUso.SolicitacaoUseCase.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GC.PA.C01.Api.Controllers;

[ApiController]
[Authorize(Roles = "Inquilino")]
[Route("api/[controller]")]
public class InquilinoController(
    CadastrarSolicitacao cadastrarSolicitacao,
    ActualizarSolicitacao actualizarSolicitacao,
    RemoverSolicitacao removerSolicitacao,
    PesquisarPorIdSolicitacao pesquisarPorIdSolicitacao,
    PesquisarPorTextoSolicitacao pesquisarPorTextoSolicitacao,
    PesquisarTodosSolicitacao pesquisarTodosSolicitacao) : ControllerBase
{
    // ─── Solicitacao ─────────────────────────────────────────────────

    [HttpPost("solicitacao")]
    public async Task<IActionResult> CadastrarSolicitacao([FromBody] CadastrarSolicitacaoDTO dto)
    {
        if (!ModelState.IsValid) return StatusCode(400, ModelState);
        var (dados, mensagem, codigo) = await cadastrarSolicitacao.Executar(dto);
        return StatusCode(codigo, new { dados, mensagem, codigo });
    }

    [HttpPut("solicitacao/{id:int}")]
    public async Task<IActionResult> ActualizarSolicitacao(int id, [FromBody] ActualizarSolicitacaoDTO dto)
    {
        if (!ModelState.IsValid) return StatusCode(400, ModelState);
        var (dados, mensagem, codigo) = await actualizarSolicitacao.Executar(id, dto);
        return StatusCode(codigo, new { dados, mensagem, codigo });
    }

    [HttpDelete("solicitacao/{id:int}")]
    public async Task<IActionResult> RemoverSolicitacao(int id)
    {
        var (mensagem, codigo) = await removerSolicitacao.Executar(id);
        return StatusCode(codigo, new { mensagem, codigo });
    }

    [HttpGet("solicitacao/{id:int}")]
    public async Task<IActionResult> PesquisarPorIdSolicitacao(int id)
    {
        var (dados, mensagem, codigo) = await pesquisarPorIdSolicitacao.Executar(id);
        return StatusCode(codigo, new { dados, mensagem, codigo });
    }

    [HttpGet("solicitacao/pesquisar/{texto}")]
    public async Task<IActionResult> PesquisarPorTextoSolicitacao(string texto, [FromQuery] int pagina = 1, [FromQuery] int quantidade = 20)
    {
        var (dados, mensagem, codigo) = await pesquisarPorTextoSolicitacao.Executar(texto, pagina, quantidade);
        return StatusCode(codigo, new { dados, mensagem, codigo });
    }

    [HttpGet("solicitacao")]
    public async Task<IActionResult> PesquisarTodosSolicitacao([FromQuery] int pagina = 1, [FromQuery] int quantidade = 20)
    {
        var (dados, mensagem, codigo) = await pesquisarTodosSolicitacao.Executar(pagina, quantidade);
        return StatusCode(codigo, new { dados, mensagem, codigo });
    }
}
