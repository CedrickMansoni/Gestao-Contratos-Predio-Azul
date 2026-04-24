using GC.PA.C03.Aplicacao.CasosUso.FuncionarioUseCase.DTOs;
using GC.PA.C04.Dominio.Interfaces;

namespace GC.PA.C03.Aplicacao.CasosUso.FuncionarioUseCase.Queries;

public class PesquisarTodosFuncionario(IPesquisarTodosRepositorio<FuncionarioModel> pesquisar)
{
    public async Task<(IEnumerable<FuncionarioDTO> dados, string mensagem, int codigo)> Executar(int pagina = 1, int quantidade = 20)
    {
        var (dados, mensagem, codigo) = await pesquisar.PesquisarTodosAsync(pagina, quantidade);

        var dtos = dados.Select(f => new FuncionarioDTO
        {
            FuncionarioId = f.Id,
            FuncionarioNome = f.Nome,
            FuncionarioTelefone = f.Telefone,
            FuncionarioEstado = f.Estado,
            FuncionarioIdPerfil = f.IdPerfil,
            FuncionarioPerfil = f.Perfil?.Descricao ?? string.Empty
        });

        return (dtos, mensagem, codigo);
    }
}
