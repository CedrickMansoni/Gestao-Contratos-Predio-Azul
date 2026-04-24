using GC.PA.C03.Aplicacao.CasosUso.SolicitacaoUseCase.DTOs;
using GC.PA.C04.Dominio.Interfaces;

namespace GC.PA.C03.Aplicacao.CasosUso.SolicitacaoUseCase.Command;

public class CadastrarSolicitacao(ICadastrarRepositorio<SolicitacaoModel> cadastrar)
{
    public async Task<(CadastrarSolicitacaoDTO? dados, string mensagem, int codigo)> Executar(CadastrarSolicitacaoDTO dto)
    {
        var model = new SolicitacaoModel
        {
            Nome = dto.SolicitacaoNome,
            Telefone = dto.SolicitacaoTelefone
        };
        var (dado, mensagem, codigo) = await cadastrar.CadastrarAsync(model);
        if (dado is null) return (null, mensagem, codigo);
        return (dto, mensagem, codigo);
    }
}
