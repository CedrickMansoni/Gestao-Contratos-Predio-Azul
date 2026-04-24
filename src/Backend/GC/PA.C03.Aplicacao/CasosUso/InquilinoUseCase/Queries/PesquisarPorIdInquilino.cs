using GC.PA.C03.Aplicacao.CasosUso.InquilinoUseCase.DTOs;
using GC.PA.C04.Dominio.Interfaces;

namespace GC.PA.C03.Aplicacao.CasosUso.InquilinoUseCase.Queries;

public class PesquisarPorIdInquilino(IPesquisarPorIdRepositorio<InquilinoModel> pesquisar)
{
    public async Task<(InquilinoDTO? dados, string mensagem, int codigo)> Executar(int id)
    {
        var (dado, mensagem, codigo) = await pesquisar.PesquisarPorIdAsync(id);
        if (dado is null) return (null, mensagem, codigo);

        var dto = new InquilinoDTO
        {
            InquilinoId = dado.Id,
            InquilinoNome = dado.Nome,
            InquilinoTelefone = dado.Telefone,
            InquilinoEstado = dado.Estado
        };

        return (dto, mensagem, codigo);
    }
}
