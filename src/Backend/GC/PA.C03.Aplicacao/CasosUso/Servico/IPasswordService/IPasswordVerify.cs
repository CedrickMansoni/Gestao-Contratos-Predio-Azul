namespace GC.PA.C03.Aplicacao.CasosUso.Servico.IPasswordService;

public interface IPasswordVerify
{
    Task<bool> VerifyAsync(string senha, string hashArmazenado, string saltArmazenado);
}
