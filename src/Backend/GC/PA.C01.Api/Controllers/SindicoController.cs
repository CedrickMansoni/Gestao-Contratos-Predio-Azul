using GC.PA.C03.Aplicacao.CasosUso.ContratoUseCase.Command;
using GC.PA.C03.Aplicacao.CasosUso.ContratoUseCase.DTOs;
using GC.PA.C03.Aplicacao.CasosUso.ContratoUseCase.Queries;
using GC.PA.C03.Aplicacao.CasosUso.FotoUseCase.Command;
using GC.PA.C03.Aplicacao.CasosUso.FotoUseCase.DTOs;
using GC.PA.C03.Aplicacao.CasosUso.FotoUseCase.Queries;
using GC.PA.C03.Aplicacao.CasosUso.ImovelUseCase.Command;
using GC.PA.C03.Aplicacao.CasosUso.ImovelUseCase.DTOs;
using GC.PA.C03.Aplicacao.CasosUso.ImovelUseCase.Queries;
using GC.PA.C03.Aplicacao.CasosUso.PerfilUseCase.Command;
using GC.PA.C03.Aplicacao.CasosUso.PerfilUseCase.DTOs;
using GC.PA.C03.Aplicacao.CasosUso.PerfilUseCase.Queries;
using GC.PA.C03.Aplicacao.CasosUso.RespostaUseCase.Command;
using GC.PA.C03.Aplicacao.CasosUso.RespostaUseCase.DTOs;
using GC.PA.C03.Aplicacao.CasosUso.RespostaUseCase.Queries;
using GC.PA.C03.Aplicacao.CasosUso.SmsUseCase.Command;
using GC.PA.C03.Aplicacao.CasosUso.SmsUseCase.DTOs;
using GC.PA.C03.Aplicacao.CasosUso.SmsUseCase.Queries;
using GC.PA.C03.Aplicacao.CasosUso.TipoImovelUseCase.Command;
using GC.PA.C03.Aplicacao.CasosUso.TipoImovelUseCase.DTOs;
using GC.PA.C03.Aplicacao.CasosUso.TipoImovelUseCase.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GC.PA.C01.Api.Controllers;

[ApiController]
[Authorize(Roles = "Sindico")]
[Route("api/[controller]")]
public class SindicoController(
    CadastrarPerfil cadastrarPerfil,
    ActualizarPerfil actualizarPerfil,
    RemoverPerfil removerPerfil,
    PesquisarPorIdPerfil pesquisarPorIdPerfil,
    PesquisarPorTextoPerfil pesquisarPorTextoPerfil,
    PesquisarTodosPerfil pesquisarTodosPerfil,
    CadastrarTipoImovel cadastrarTipoImovel,
    ActualizarTipoImovel actualizarTipoImovel,
    RemoverTipoImovel removerTipoImovel,
    PesquisarPorIdTipoImovel pesquisarPorIdTipoImovel,
    PesquisarPorTextoTipoImovel pesquisarPorTextoTipoImovel,
    PesquisarTodosTipoImovel pesquisarTodosTipoImovel,
    CadastrarImovel cadastrarImovel,
    ActualizarImovel actualizarImovel,
    RemoverImovel removerImovel,
    PesquisarPorIdImovel pesquisarPorIdImovel,
    PesquisarPorTextoImovel pesquisarPorTextoImovel,
    PesquisarTodosImovel pesquisarTodosImovel,
    CadastrarContrato cadastrarContrato,
    ActualizarContrato actualizarContrato,
    RemoverContrato removerContrato,
    PesquisarPorIdContrato pesquisarPorIdContrato,
    PesquisarTodosContrato pesquisarTodosContrato,
    CadastrarSms cadastrarSms,
    ActualizarSms actualizarSms,
    RemoverSms removerSms,
    PesquisarPorIdSms pesquisarPorIdSms,
    PesquisarPorTextoSms pesquisarPorTextoSms,
    PesquisarTodosSms pesquisarTodosSms,
    CadastrarResposta cadastrarResposta,
    ActualizarResposta actualizarResposta,
    RemoverResposta removerResposta,
    PesquisarPorIdResposta pesquisarPorIdResposta,
    PesquisarPorTextoResposta pesquisarPorTextoResposta,
    PesquisarTodosResposta pesquisarTodosResposta,
    CadastrarFoto cadastrarFoto,
    ActualizarFoto actualizarFoto,
    RemoverFoto removerFoto,
    PesquisarPorIdFoto pesquisarPorIdFoto,
    PesquisarPorTextoFoto pesquisarPorTextoFoto,
    PesquisarTodosFoto pesquisarTodosFoto) : ControllerBase
{
    // ─── Perfil ──────────────────────────────────────────────────────

    [HttpPost("perfil")]
    public async Task<IActionResult> CadastrarPerfil([FromBody] CadastrarPerfilDTO dto)
    {
        if (!ModelState.IsValid) return StatusCode(400, ModelState);
        var (dados, mensagem, codigo) = await cadastrarPerfil.Executar(dto);
        return StatusCode(codigo, new { dados, mensagem, codigo });
    }

    [HttpPut("perfil/{id:int}")]
    public async Task<IActionResult> ActualizarPerfil(int id, [FromBody] ActualizarPerfilDTO dto)
    {
        if (!ModelState.IsValid) return StatusCode(400, ModelState);
        var (dados, mensagem, codigo) = await actualizarPerfil.Executar(id, dto);
        return StatusCode(codigo, new { dados, mensagem, codigo });
    }

    [HttpDelete("perfil/{id:int}")]
    public async Task<IActionResult> RemoverPerfil(int id)
    {
        var (mensagem, codigo) = await removerPerfil.Executar(id);
        return StatusCode(codigo, new { mensagem, codigo });
    }

    [HttpGet("perfil/{id:int}")]
    public async Task<IActionResult> PesquisarPorIdPerfil(int id)
    {
        var (dados, mensagem, codigo) = await pesquisarPorIdPerfil.Executar(id);
        return StatusCode(codigo, new { dados, mensagem, codigo });
    }

    [HttpGet("perfil/pesquisar/{texto}")]
    public async Task<IActionResult> PesquisarPorTextoPerfil(string texto, [FromQuery] int pagina = 1, [FromQuery] int quantidade = 20)
    {
        var (dados, mensagem, codigo) = await pesquisarPorTextoPerfil.Executar(texto, pagina, quantidade);
        return StatusCode(codigo, new { dados, mensagem, codigo });
    }

    [HttpGet("perfil")]
    public async Task<IActionResult> PesquisarTodosPerfil([FromQuery] int pagina = 1, [FromQuery] int quantidade = 20)
    {
        var (dados, mensagem, codigo) = await pesquisarTodosPerfil.Executar(pagina, quantidade);
        return StatusCode(codigo, new { dados, mensagem, codigo });
    }

    // ─── TipoImovel ──────────────────────────────────────────────────

    [HttpPost("tipoimovel")]
    public async Task<IActionResult> CadastrarTipoImovel([FromBody] CadastrarTipoImovelDTO dto)
    {
        if (!ModelState.IsValid) return StatusCode(400, ModelState);
        var (dados, mensagem, codigo) = await cadastrarTipoImovel.Executar(dto);
        return StatusCode(codigo, new { dados, mensagem, codigo });
    }

    [HttpPut("tipoimovel/{id:int}")]
    public async Task<IActionResult> ActualizarTipoImovel(int id, [FromBody] ActualizarTipoImovelDTO dto)
    {
        if (!ModelState.IsValid) return StatusCode(400, ModelState);
        var (dados, mensagem, codigo) = await actualizarTipoImovel.Executar(id, dto);
        return StatusCode(codigo, new { dados, mensagem, codigo });
    }

    [HttpDelete("tipoimovel/{id:int}")]
    public async Task<IActionResult> RemoverTipoImovel(int id)
    {
        var (mensagem, codigo) = await removerTipoImovel.Executar(id);
        return StatusCode(codigo, new { mensagem, codigo });
    }

    [HttpGet("tipoimovel/{id:int}")]
    public async Task<IActionResult> PesquisarPorIdTipoImovel(int id)
    {
        var (dados, mensagem, codigo) = await pesquisarPorIdTipoImovel.Executar(id);
        return StatusCode(codigo, new { dados, mensagem, codigo });
    }

    [HttpGet("tipoimovel/pesquisar/{texto}")]
    public async Task<IActionResult> PesquisarPorTextoTipoImovel(string texto, [FromQuery] int pagina = 1, [FromQuery] int quantidade = 20)
    {
        var (dados, mensagem, codigo) = await pesquisarPorTextoTipoImovel.Executar(texto, pagina, quantidade);
        return StatusCode(codigo, new { dados, mensagem, codigo });
    }

    [HttpGet("tipoimovel")]
    public async Task<IActionResult> PesquisarTodosTipoImovel([FromQuery] int pagina = 1, [FromQuery] int quantidade = 20)
    {
        var (dados, mensagem, codigo) = await pesquisarTodosTipoImovel.Executar(pagina, quantidade);
        return StatusCode(codigo, new { dados, mensagem, codigo });
    }

    // ─── Imovel ──────────────────────────────────────────────────────

    [HttpPost("imovel")]
    public async Task<IActionResult> CadastrarImovel([FromBody] CadastrarImovelDTO dto)
    {
        if (!ModelState.IsValid) return StatusCode(400, ModelState);
        var (dados, mensagem, codigo) = await cadastrarImovel.Executar(dto);
        return StatusCode(codigo, new { dados, mensagem, codigo });
    }

    [HttpPut("imovel/{id:int}")]
    public async Task<IActionResult> ActualizarImovel(int id, [FromBody] ActualizarImovelDTO dto)
    {
        if (!ModelState.IsValid) return StatusCode(400, ModelState);
        var (dados, mensagem, codigo) = await actualizarImovel.Executar(id, dto);
        return StatusCode(codigo, new { dados, mensagem, codigo });
    }

    [HttpDelete("imovel/{id:int}")]
    public async Task<IActionResult> RemoverImovel(int id)
    {
        var (mensagem, codigo) = await removerImovel.Executar(id);
        return StatusCode(codigo, new { mensagem, codigo });
    }

    [HttpGet("imovel/{id:int}")]
    public async Task<IActionResult> PesquisarPorIdImovel(int id)
    {
        var (dados, mensagem, codigo) = await pesquisarPorIdImovel.Executar(id);
        return StatusCode(codigo, new { dados, mensagem, codigo });
    }

    [HttpGet("imovel/pesquisar/{texto}")]
    public async Task<IActionResult> PesquisarPorTextoImovel(string texto, [FromQuery] int pagina = 1, [FromQuery] int quantidade = 20)
    {
        var (dados, mensagem, codigo) = await pesquisarPorTextoImovel.Executar(texto, pagina, quantidade);
        return StatusCode(codigo, new { dados, mensagem, codigo });
    }

    [HttpGet("imovel")]
    public async Task<IActionResult> PesquisarTodosImovel([FromQuery] int pagina = 1, [FromQuery] int quantidade = 20)
    {
        var (dados, mensagem, codigo) = await pesquisarTodosImovel.Executar(pagina, quantidade);
        return StatusCode(codigo, new { dados, mensagem, codigo });
    }

    // ─── Imovel/Foto ─────────────────────────────────────────────────

    [HttpPost("imovel/foto")]
    public async Task<IActionResult> CadastrarFoto([FromBody] CadastrarFotoDTO dto)
    {
        if (!ModelState.IsValid) return StatusCode(400, ModelState);
        var (dados, mensagem, codigo) = await cadastrarFoto.Executar(dto);
        return StatusCode(codigo, new { dados, mensagem, codigo });
    }

    [HttpPut("imovel/foto/{id:int}")]
    public async Task<IActionResult> ActualizarFoto(int id, [FromBody] ActualizarFotoDTO dto)
    {
        if (!ModelState.IsValid) return StatusCode(400, ModelState);
        var (dados, mensagem, codigo) = await actualizarFoto.Executar(id, dto);
        return StatusCode(codigo, new { dados, mensagem, codigo });
    }

    [HttpDelete("imovel/foto/{id:int}")]
    public async Task<IActionResult> RemoverFoto(int id)
    {
        var (mensagem, codigo) = await removerFoto.Executar(id);
        return StatusCode(codigo, new { mensagem, codigo });
    }

    [HttpGet("imovel/foto/{id:int}")]
    public async Task<IActionResult> PesquisarPorIdFoto(int id)
    {
        var (dados, mensagem, codigo) = await pesquisarPorIdFoto.Executar(id);
        return StatusCode(codigo, new { dados, mensagem, codigo });
    }

    [HttpGet("imovel/foto/pesquisar/{texto}")]
    public async Task<IActionResult> PesquisarPorTextoFoto(string texto, [FromQuery] int pagina = 1, [FromQuery] int quantidade = 20)
    {
        var (dados, mensagem, codigo) = await pesquisarPorTextoFoto.Executar(texto, pagina, quantidade);
        return StatusCode(codigo, new { dados, mensagem, codigo });
    }

    [HttpGet("imovel/foto")]
    public async Task<IActionResult> PesquisarTodosFoto([FromQuery] int pagina = 1, [FromQuery] int quantidade = 20)
    {
        var (dados, mensagem, codigo) = await pesquisarTodosFoto.Executar(pagina, quantidade);
        return StatusCode(codigo, new { dados, mensagem, codigo });
    }

    // ─── Contrato ────────────────────────────────────────────────────

    [HttpPost("contrato")]
    public async Task<IActionResult> CadastrarContrato([FromBody] CadastrarContratoDTO dto)
    {
        if (!ModelState.IsValid) return StatusCode(400, ModelState);
        var (dados, mensagem, codigo) = await cadastrarContrato.Executar(dto);
        return StatusCode(codigo, new { dados, mensagem, codigo });
    }

    [HttpPut("contrato/{id:int}")]
    public async Task<IActionResult> ActualizarContrato(int id, [FromBody] ActualizarContratoDTO dto)
    {
        if (!ModelState.IsValid) return StatusCode(400, ModelState);
        var (dados, mensagem, codigo) = await actualizarContrato.Executar(id, dto);
        return StatusCode(codigo, new { dados, mensagem, codigo });
    }

    [HttpDelete("contrato/{id:int}")]
    public async Task<IActionResult> RemoverContrato(int id)
    {
        var (mensagem, codigo) = await removerContrato.Executar(id);
        return StatusCode(codigo, new { mensagem, codigo });
    }

    [HttpGet("contrato/{id:int}")]
    public async Task<IActionResult> PesquisarPorIdContrato(int id)
    {
        var (dados, mensagem, codigo) = await pesquisarPorIdContrato.Executar(id);
        return StatusCode(codigo, new { dados, mensagem, codigo });
    }

    [HttpGet("contrato")]
    public async Task<IActionResult> PesquisarTodosContrato([FromQuery] int pagina = 1, [FromQuery] int quantidade = 20)
    {
        var (dados, mensagem, codigo) = await pesquisarTodosContrato.Executar(pagina, quantidade);
        return StatusCode(codigo, new { dados, mensagem, codigo });
    }

    // ─── Sms ─────────────────────────────────────────────────────────

    [HttpPost("sms")]
    public async Task<IActionResult> CadastrarSms([FromBody] CadastrarSmsDTO dto)
    {
        if (!ModelState.IsValid) return StatusCode(400, ModelState);
        var (dados, mensagem, codigo) = await cadastrarSms.Executar(dto);
        return StatusCode(codigo, new { dados, mensagem, codigo });
    }

    [HttpPut("sms/{id:int}")]
    public async Task<IActionResult> ActualizarSms(int id, [FromBody] ActualizarSmsDTO dto)
    {
        if (!ModelState.IsValid) return StatusCode(400, ModelState);
        var (dados, mensagem, codigo) = await actualizarSms.Executar(id, dto);
        return StatusCode(codigo, new { dados, mensagem, codigo });
    }

    [HttpDelete("sms/{id:int}")]
    public async Task<IActionResult> RemoverSms(int id)
    {
        var (mensagem, codigo) = await removerSms.Executar(id);
        return StatusCode(codigo, new { mensagem, codigo });
    }

    [HttpGet("sms/{id:int}")]
    public async Task<IActionResult> PesquisarPorIdSms(int id)
    {
        var (dados, mensagem, codigo) = await pesquisarPorIdSms.Executar(id);
        return StatusCode(codigo, new { dados, mensagem, codigo });
    }

    [HttpGet("sms/pesquisar/{texto}")]
    public async Task<IActionResult> PesquisarPorTextoSms(string texto, [FromQuery] int pagina = 1, [FromQuery] int quantidade = 20)
    {
        var (dados, mensagem, codigo) = await pesquisarPorTextoSms.Executar(texto, pagina, quantidade);
        return StatusCode(codigo, new { dados, mensagem, codigo });
    }

    [HttpGet("sms")]
    public async Task<IActionResult> PesquisarTodosSms([FromQuery] int pagina = 1, [FromQuery] int quantidade = 20)
    {
        var (dados, mensagem, codigo) = await pesquisarTodosSms.Executar(pagina, quantidade);
        return StatusCode(codigo, new { dados, mensagem, codigo });
    }

    // ─── Resposta ────────────────────────────────────────────────────

    [HttpPost("resposta")]
    public async Task<IActionResult> CadastrarResposta([FromBody] CadastrarRespostaDTO dto)
    {
        if (!ModelState.IsValid) return StatusCode(400, ModelState);
        var (dados, mensagem, codigo) = await cadastrarResposta.Executar(dto);
        return StatusCode(codigo, new { dados, mensagem, codigo });
    }

    [HttpPut("resposta/{id:int}")]
    public async Task<IActionResult> ActualizarResposta(int id, [FromBody] ActualizarRespostaDTO dto)
    {
        if (!ModelState.IsValid) return StatusCode(400, ModelState);
        var (dados, mensagem, codigo) = await actualizarResposta.Executar(id, dto);
        return StatusCode(codigo, new { dados, mensagem, codigo });
    }

    [HttpDelete("resposta/{id:int}")]
    public async Task<IActionResult> RemoverResposta(int id)
    {
        var (mensagem, codigo) = await removerResposta.Executar(id);
        return StatusCode(codigo, new { mensagem, codigo });
    }

    [HttpGet("resposta/{id:int}")]
    public async Task<IActionResult> PesquisarPorIdResposta(int id)
    {
        var (dados, mensagem, codigo) = await pesquisarPorIdResposta.Executar(id);
        return StatusCode(codigo, new { dados, mensagem, codigo });
    }

    [HttpGet("resposta/pesquisar/{texto}")]
    public async Task<IActionResult> PesquisarPorTextoResposta(string texto, [FromQuery] int pagina = 1, [FromQuery] int quantidade = 20)
    {
        var (dados, mensagem, codigo) = await pesquisarPorTextoResposta.Executar(texto, pagina, quantidade);
        return StatusCode(codigo, new { dados, mensagem, codigo });
    }

    [HttpGet("resposta")]
    public async Task<IActionResult> PesquisarTodosResposta([FromQuery] int pagina = 1, [FromQuery] int quantidade = 20)
    {
        var (dados, mensagem, codigo) = await pesquisarTodosResposta.Executar(pagina, quantidade);
        return StatusCode(codigo, new { dados, mensagem, codigo });
    }
}
