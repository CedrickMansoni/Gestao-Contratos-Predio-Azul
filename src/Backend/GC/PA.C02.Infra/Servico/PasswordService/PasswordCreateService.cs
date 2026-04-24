using GC.PA.C03.Aplicacao.CasosUso.Servico.IPasswordService;

namespace GC.PA.C02.Infra.Servico.PasswordService;

public class PasswordCreateService : IPasswordCreate
{
    public Task<string> GenerateAsync() =>
        Task.FromResult(new Random().NextInt64(100000, 999999).ToString());
}
