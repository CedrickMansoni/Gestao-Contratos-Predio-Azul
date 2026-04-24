using GC.PA.C03.Aplicacao.CasosUso.SmsUseCase.DTOs;
using GC.PA.C04.Dominio.Interfaces;

namespace GC.PA.C03.Aplicacao.CasosUso.SmsUseCase.Queries;

public class PesquisarPorIdSms(IPesquisarPorIdRepositorio<SmsModel> pesquisar)
{
    public async Task<(SmsDTO? dados, string mensagem, int codigo)> Executar(int id)
    {
        var (dado, mensagem, codigo) = await pesquisar.PesquisarPorIdAsync(id);
        if (dado is null) return (null, mensagem, codigo);

        var dto = new SmsDTO
        {
            SmsId = dado.Id,
            SmsMensagem = dado.Mensagem,
            SmsEstado = dado.Estado,
            SmsData = dado.Data,
            SmsIdFuncionario = dado.IdFuncionario,
            SmsFuncionario = dado.Funcionario?.Nome ?? string.Empty,
            SmsIdInquilino = dado.IdInquilino,
            SmsInquilino = dado.Inquilino?.Nome ?? string.Empty
        };
        return (dto, mensagem, codigo);
    }
}
