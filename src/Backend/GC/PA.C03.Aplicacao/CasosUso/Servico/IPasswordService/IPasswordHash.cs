namespace GC.PA.C03.Aplicacao.CasosUso.Servico.IPasswordService;

public interface IPasswordHash
{
    Task<(string Hash, string Salt)> HashAsync(string senha);
}
