using GC.PA.C03.Aplicacao.CasosUso.SmsUseCase.DTOs;
using GC.PA.C04.Dominio.Interfaces;

namespace GC.PA.C03.Aplicacao.CasosUso.SmsUseCase.Command;

public class CadastrarSms(ICadastrarRepositorio<SmsModel> cadastrar)
{
    public async Task<(CadastrarSmsDTO? dados, string mensagem, int codigo)> Executar(CadastrarSmsDTO dto)
    {
        var model = new SmsModel
        {
            Mensagem = dto.SmsMensagem,
            IdFuncionario = dto.SmsIdFuncionario,
            IdInquilino = dto.SmsIdInquilino
        };
        var (dado, mensagem, codigo) = await cadastrar.CadastrarAsync(model);
        if (dado is null) return (null, mensagem, codigo);
        return (dto, mensagem, codigo);
    }
}
