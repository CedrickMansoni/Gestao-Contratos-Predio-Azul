using GC.PA.C03.Aplicacao.CasosUso.FuncionarioUseCase.DTOs;
using GC.PA.C04.Dominio.Interfaces;

namespace GC.PA.C03.Aplicacao.CasosUso.FuncionarioUseCase.Command;

public class ActualizarFuncionario(
    IPesquisarPorIdRepositorio<FuncionarioModel> pesquisarPorId,
    IActualizarRepositorio<FuncionarioModel> actualizar)
{
    public async Task<(ActualizarFuncionarioDTO? dados, string mensagem, int codigo)> Executar(int id, ActualizarFuncionarioDTO dto)
    {
        var (existente, _, _) = await pesquisarPorId.PesquisarPorIdAsync(id);
        if (existente is null) return (null, "Funcionario nao encontrado", 404);

        var model = new FuncionarioModel
        {
            Nome = dto.FuncionarioNome,
            Telefone = dto.FuncionarioTelefone,
            Senha = existente.Senha,
            Salt = existente.Salt,
            Estado = dto.FuncionarioEstado,
            IdPerfil = dto.FuncionarioIdPerfil
        };

        var (dado, mensagem, codigo) = await actualizar.ActualizarAsync(id, model);
        if (dado is null) return (null, mensagem, codigo);

        return (dto, mensagem, codigo);
    }
}
