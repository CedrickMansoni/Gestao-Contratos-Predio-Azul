namespace GC.PA.C03.Aplicacao.CasosUso.Servico.ITokenService;

public interface ITokenService
{
    string GerarToken(int usuarioId, string nome, string telefone, string role, string tipoUsuario);
}
