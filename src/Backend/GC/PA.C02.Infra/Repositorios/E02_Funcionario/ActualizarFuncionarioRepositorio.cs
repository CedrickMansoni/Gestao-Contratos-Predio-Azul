using GC.PA.C02.Infra.Data;
using GC.PA.C04.Dominio.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GC.PA.C02.Infra.Repositorios.E02_Funcionario;

public class ActualizarFuncionarioRepositorio(PADbContext context) : IActualizarRepositorio<FuncionarioModel>
{
    public async Task<(FuncionarioModel? dado, string mensagem, int codigo)> ActualizarAsync(int id, FuncionarioModel model)
    {
        try
        {
            var funcionario = await context.TabelaFuncionario.FindAsync(id);
            if (funcionario is null)
                return (null, "Funcionario nao encontrado", 404);

            funcionario.Nome = model.Nome;
            funcionario.Telefone = model.Telefone;
            funcionario.Senha = model.Senha;
            funcionario.Salt = model.Salt;
            funcionario.Estado = model.Estado;
            funcionario.IdPerfil = model.IdPerfil;

            return await context.SaveChangesAsync() > 0 ?
                (funcionario, "Funcionario actualizado com sucesso", 200) :
                (null, "Nao foi possivel actualizar o funcionario", 500);
        }
        catch (DbUpdateException ex)
        {
            return (null, ex.ToString(), 500);
        }
    }
}
