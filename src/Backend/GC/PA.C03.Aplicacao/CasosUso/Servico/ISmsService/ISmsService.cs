namespace GC.PA.C03.Aplicacao.CasosUso.Servico.ISmsService;

public interface ISmsService
{
    Task<bool> EnviarAsync(string telefone, string mensagemTexto, string nif);
}
