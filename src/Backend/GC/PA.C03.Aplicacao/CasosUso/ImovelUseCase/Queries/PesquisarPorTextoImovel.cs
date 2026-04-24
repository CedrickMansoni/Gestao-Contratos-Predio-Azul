using GC.PA.C03.Aplicacao.CasosUso.ImovelUseCase.DTOs;
using GC.PA.C04.Dominio.Interfaces;

namespace GC.PA.C03.Aplicacao.CasosUso.ImovelUseCase.Queries;

public class PesquisarPorTextoImovel(IPesquisarPorTextoRepositorio<ImovelModel> pesquisar)
{
    public async Task<(IEnumerable<ImovelDTO> dados, string mensagem, int codigo)> Executar(string texto, int pagina = 1, int quantidade = 20)
    {
        var (dados, mensagem, codigo) = await pesquisar.PesquisarPorTextoAsync(texto, pagina, quantidade);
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
