using GC.PA.C03.Aplicacao.CasosUso.ImovelUseCase.DTOs;
using GC.PA.C04.Dominio.Interfaces;

namespace GC.PA.C03.Aplicacao.CasosUso.ImovelUseCase.Queries;

public class PesquisarPorIdImovel(IPesquisarPorIdRepositorio<ImovelModel> pesquisar)
{
    public async Task<(ImovelDTO? dados, string mensagem, int codigo)> Executar(int id)
    {
        var (dado, mensagem, codigo) = await pesquisar.PesquisarPorIdAsync(id);
        if (dado is null) return (null, mensagem, codigo);

        var dto = new ImovelDTO
        {
            ImovelId = dado.Id,
            ImovelDescricao = dado.Descricao,
            ImovelTipologia = dado.Tipologia,
            ImovelPreco = dado.Preco,
            ImovelEstado = dado.Estado,
            ImovelIdFuncionario = dado.IdFuncionario,
            ImovelFuncionario = dado.Funcionario?.Nome ?? string.Empty,
            ImovelIdTipoImovel = dado.IdTipoImovel,
            ImovelTipoImovel = dado.TipoImovel?.Descricao ?? string.Empty
        };
        return (dto, mensagem, codigo);
    }
}
