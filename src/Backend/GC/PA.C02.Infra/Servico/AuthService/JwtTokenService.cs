using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using GC.PA.C03.Aplicacao.CasosUso.Servico.ITokenService;
using Microsoft.IdentityModel.Tokens;

namespace GC.PA.C02.Infra.Servico.AuthService;

public class JwtTokenService(IConfiguration configuration) : ITokenService
{
    public string GerarToken(int usuarioId, string nome, string telefone, string role, string tipoUsuario)
    {
        string chave = configuration["Jwt:Key"] ?? throw new InvalidOperationException("Jwt:Key não configurada.");
        string issuer = configuration["Jwt:Issuer"] ?? "GC.API";
        string audience = configuration["Jwt:Audience"] ?? "GC.Client";

        int expiraMinutos = 120;
        string? expiraConfig = configuration["Jwt:ExpiryMinutes"];
        if (!string.IsNullOrWhiteSpace(expiraConfig) && int.TryParse(expiraConfig, out int valor))
            expiraMinutos = valor;

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, usuarioId.ToString()),
            new(JwtRegisteredClaimNames.UniqueName, nome),
            new("telefone", telefone),
            new(ClaimTypes.Role, role),
            new("tipo_usuario", tipoUsuario)
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(chave));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(expiraMinutos),
            signingCredentials: creds);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
