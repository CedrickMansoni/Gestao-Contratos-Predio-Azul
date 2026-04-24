using GC.PA.C03.Aplicacao.CasosUso.RespostaUseCase.DTOs;
using GC.PA.C04.Dominio.Interfaces;

namespace GC.PA.C03.Aplicacao.CasosUso.RespostaUseCase.Command;

public class CadastrarResposta(ICadastrarRepositorio<RespostaModel> cadastrar)
{
    public async Task<(CadastrarRespostaDTO? dados, string mensagem, int codigo)> Executar(CadastrarRespostaDTO dto)
    {
        var model = new RespostaModel
        {
            Resposta = dto.RespostaTexto,
            IdSolicitacao = dto.RespostaIdSolicitacao,
            IdFuncionario = dto.RespostaIdFuncionario
        };
        var (dado, mensagem, codigo) = await cadastrar.CadastrarAsync(model);
        if (dado is null) return (null, mensagem, codigo);
        return (dto, mensagem, codigo);
    }
}
