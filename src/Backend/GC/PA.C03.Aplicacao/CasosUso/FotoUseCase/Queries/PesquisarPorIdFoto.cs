using GC.PA.C03.Aplicacao.CasosUso.FotoUseCase.DTOs;
using GC.PA.C04.Dominio.Interfaces;

namespace GC.PA.C03.Aplicacao.CasosUso.FotoUseCase.Queries;

public class PesquisarPorIdFoto(IPesquisarPorIdRepositorio<FotoModel> pesquisar)
{
    public async Task<(FotoDTO? dados, string mensagem, int codigo)> Executar(int id)
    {
        var (dado, mensagem, codigo) = await pesquisar.PesquisarPorIdAsync(id);
        if (dado is null) return (null, mensagem, codigo);

        var dto = new FotoDTO
        {
            FotoId = dado.Id,
            FotoIdImovel = dado.IdImovel,
            FotoImovel = dado.Imovel?.Descricao ?? string.Empty,
            FotoFicheiro = dado.Ficheiro
        };
        return (dto, mensagem, codigo);
    }
}
