using GC.PA.C03.Aplicacao.CasosUso.SmsUseCase.DTOs;
using GC.PA.C04.Dominio.Interfaces;

namespace GC.PA.C03.Aplicacao.CasosUso.SmsUseCase.Queries;

public class PesquisarPorTextoSms(IPesquisarPorTextoRepositorio<SmsModel> pesquisar)
{
    public async Task<(IEnumerable<SmsDTO> dados, string mensagem, int codigo)> Executar(string texto, int pagina = 1, int quantidade = 20)
    {
        var (dados, mensagem, codigo) = await pesquisar.PesquisarPorTextoAsync(texto, pagina, quantidade);
        var dtos = dados.Select(s => new SmsDTO
        {
            SmsId = s.Id,
            SmsMensagem = s.Mensagem,
            SmsEstado = s.Estado,
            SmsData = s.Data,
            SmsIdFuncionario = s.IdFuncionario,
            SmsFuncionario = s.Funcionario?.Nome ?? string.Empty,
            SmsIdInquilino = s.IdInquilino,
            SmsInquilino = s.Inquilino?.Nome ?? string.Empty
        });
        return (dtos, mensagem, codigo);
    }
}
