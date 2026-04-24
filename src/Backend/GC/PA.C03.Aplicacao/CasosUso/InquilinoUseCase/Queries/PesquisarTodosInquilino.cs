using GC.PA.C03.Aplicacao.CasosUso.InquilinoUseCase.DTOs;
using GC.PA.C04.Dominio.Interfaces;

namespace GC.PA.C03.Aplicacao.CasosUso.InquilinoUseCase.Queries;

public class PesquisarTodosInquilino(IPesquisarTodosRepositorio<InquilinoModel> pesquisar)
{
    public async Task<(IEnumerable<InquilinoDTO> dados, string mensagem, int codigo)> Executar(int pagina = 1, int quantidade = 20)
    {
        var (dados, mensagem, codigo) = await pesquisar.PesquisarTodosAsync(pagina, quantidade);

        var dtos = dados.Select(i => new InquilinoDTO
        {
            InquilinoId = i.Id,
            InquilinoNome = i.Nome,
            InquilinoTelefone = i.Telefone,
            InquilinoEstado = i.Estado
        });

        return (dtos, mensagem, codigo);
    }
}
