using GC.PA.C02.Infra.Data;
using GC.PA.C04.Dominio.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GC.PA.C02.Infra.Repositorios.E01_Perfil;

public class CadastrarPerfilRepositorio(PADbContext context) : ICadastrarRepositorio<PerfilModel>
{
    public async Task<(PerfilModel? dado, string mensagem, int codigo)> CadastrarAsync(PerfilModel model)
    {
        try
        {
            await context.TabelaPerfil.AddAsync(model);
            return await context.SaveChangesAsync() > 0 ?
                (model, "Perfil cadastrado com sucesso", 201) :
                (null, "Nao foi possivel cadastrar o perfil", 500);
        }
        catch (DbUpdateException ex)
        {
            return (null, ex.ToString(), 500);
        }
    }
}
