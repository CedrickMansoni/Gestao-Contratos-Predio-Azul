using GC.PA.C03.Aplicacao.CasosUso.AuthUseCase.Command;
using GC.PA.C03.Aplicacao.CasosUso.AuthUseCase.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GC.PA.C01.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(LoginUsuario loginUsuario) : ControllerBase
{
    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequestDTO dto)
    {
        if (!ModelState.IsValid) return StatusCode(400, ModelState);

        var (dados, mensagem, codigo) = await loginUsuario.Executar(dto);
        return StatusCode(codigo, new { dados, mensagem, codigo });
    }
}
