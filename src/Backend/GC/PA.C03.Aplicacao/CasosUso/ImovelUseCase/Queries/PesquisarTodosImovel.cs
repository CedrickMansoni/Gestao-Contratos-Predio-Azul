using GC.PA.C03.Aplicacao.CasosUso.ImovelUseCase.DTOs;
using GC.PA.C04.Dominio.Interfaces;

namespace GC.PA.C03.Aplicacao.CasosUso.ImovelUseCase.Queries;

public class PesquisarTodosImovel(IPesquisarTodosRepositorio<ImovelModel> pesquisar)
{
    public async Task<(IEnumerable<ImovelDTO> dados, string mensagem, int codigo)> Executar(int pagina = 1, int quantidade = 20)
    {
        var (dados, mensagem, codigo) = await pesquisar.PesquisarTodosAsync(pagina, quantidade);
        var dtos = dados.Select(i => new ImovelDTO
        {
            ImovelId = i.Id,
            ImovelDescricao = i.Descricao,
            ImovelTipologia = i.Tipologia,
            ImovelPreco = i.Preco,
            ImovelEstado = i.Estado,
            ImovelIdFuncionario = i.IdFuncionario,
            ImovelFuncionario = i.Funcionario?.Nome ?? string.Empty,
            ImovelIdTipoImovel = i.IdTipoImovel,
            ImovelTipoImovel = i.TipoImovel?.Descricao ?? string.Empty
        });
        return (dtos, mensagem, codigo);
    }
}
