using GC.PA.C03.Aplicacao.CasosUso.InquilinoUseCase.DTOs;
using GC.PA.C04.Dominio.Interfaces;

namespace GC.PA.C03.Aplicacao.CasosUso.InquilinoUseCase.Command;

public class ActualizarInquilino(
    IPesquisarPorIdRepositorio<InquilinoModel> pesquisarPorId,
    IActualizarRepositorio<InquilinoModel> actualizar)
{
    public async Task<(ActualizarInquilinoDTO? dados, string mensagem, int codigo)> Executar(int id, ActualizarInquilinoDTO dto)
    {
        var (existente, _, _) = await pesquisarPorId.PesquisarPorIdAsync(id);
        if (existente is null) return (null, "Inquilino nao encontrado", 404);

        var model = new InquilinoModel
        {
            Nome = dto.InquilinoNome,
            Telefone = dto.InquilinoTelefone,
            Senha = existente.Senha,
            Salt = existente.Salt,
            Estado = dto.InquilinoEstado
        };

        var (dado, mensagem, codigo) = await actualizar.ActualizarAsync(id, model);
        if (dado is null) return (null, mensagem, codigo);

        return (dto, mensagem, codigo);
    }
}
