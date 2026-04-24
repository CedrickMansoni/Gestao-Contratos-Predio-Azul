using GC.PA.C03.Aplicacao.CasosUso.FotoUseCase.DTOs;
using GC.PA.C04.Dominio.Interfaces;

namespace GC.PA.C03.Aplicacao.CasosUso.FotoUseCase.Queries;

public class PesquisarPorTextoFoto(IPesquisarPorTextoRepositorio<FotoModel> pesquisar)
{
    public async Task<(IEnumerable<FotoDTO> dados, string mensagem, int codigo)> Executar(string texto, int pagina = 1, int quantidade = 20)
    {
        var (dados, mensagem, codigo) = await pesquisar.PesquisarPorTextoAsync(texto, pagina, quantidade);
        var dtos = dados.Select(f => new FotoDTO
        {
            FotoId = f.Id,
            FotoIdImovel = f.IdImovel,
            FotoImovel = f.Imovel?.Descricao ?? string.Empty,
            FotoFicheiro = f.Ficheiro
        });
        return (dtos, mensagem, codigo);
    }
}
