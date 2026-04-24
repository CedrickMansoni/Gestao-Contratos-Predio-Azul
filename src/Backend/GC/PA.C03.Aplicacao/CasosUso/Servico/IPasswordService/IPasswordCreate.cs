namespace GC.PA.C03.Aplicacao.CasosUso.Servico.IPasswordService;

public interface IPasswordCreate
{
    Task<string> GenerateAsync();
}
