using GC.PA.C03.Aplicacao.CasosUso.SmsUseCase.DTOs;
using GC.PA.C04.Dominio.Interfaces;

namespace GC.PA.C03.Aplicacao.CasosUso.SmsUseCase.Command;

public class ActualizarSms(
    IPesquisarPorIdRepositorio<SmsModel> pesquisarPorId,
    IActualizarRepositorio<SmsModel> actualizar)
{
    public async Task<(ActualizarSmsDTO? dados, string mensagem, int codigo)> Executar(int id, ActualizarSmsDTO dto)
    {
        var (existente, _, _) = await pesquisarPorId.PesquisarPorIdAsync(id);
        if (existente is null) return (null, "Sms nao encontrado", 404);

        var model = new SmsModel
        {
            Mensagem = dto.SmsMensagem,
            Estado = dto.SmsEstado,
            Data = existente.Data,
            IdFuncionario = dto.SmsIdFuncionario,
            IdInquilino = dto.SmsIdInquilino
        };
        var (dado, mensagem, codigo) = await actualizar.ActualizarAsync(id, model);
        if (dado is null) return (null, mensagem, codigo);
        return (dto, mensagem, codigo);
    }
}
