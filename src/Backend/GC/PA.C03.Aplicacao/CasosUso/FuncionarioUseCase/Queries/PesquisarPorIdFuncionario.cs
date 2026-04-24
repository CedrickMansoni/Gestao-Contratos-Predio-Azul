using GC.PA.C03.Aplicacao.CasosUso.FuncionarioUseCase.DTOs;
using GC.PA.C04.Dominio.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GC.PA.C03.Aplicacao.CasosUso.FuncionarioUseCase.Queries;

public class PesquisarPorIdFuncionario(IPesquisarPorIdRepositorio<FuncionarioModel> pesquisar)
{
    public async Task<(FuncionarioDTO? dados, string mensagem, int codigo)> Executar(int id)
    {
        var (dado, mensagem, codigo) = await pesquisar.PesquisarPorIdAsync(id);
        if (dado is null) return (null, mensagem, codigo);

        var dto = new FuncionarioDTO
        {
            FuncionarioId = dado.Id,
            FuncionarioNome = dado.Nome,
            FuncionarioTelefone = dado.Telefone,
            FuncionarioEstado = dado.Estado,
            FuncionarioIdPerfil = dado.IdPerfil,
            FuncionarioPerfil = dado.Perfil?.Descricao ?? string.Empty
        };

        return (dto, mensagem, codigo);
    }
}
