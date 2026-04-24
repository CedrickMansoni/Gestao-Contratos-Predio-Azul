using GC.PA.C02.Infra.Data;
using GC.PA.C04.Dominio.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GC.PA.C02.Infra.Repositorios.E10_foto;

public class CadastrarFotoRepositorio(PADbContext context) : ICadastrarRepositorio<FotoModel>
{
    public async Task<(FotoModel? dado, string mensagem, int codigo)> CadastrarAsync(FotoModel model)
    {
        try
        {
            await context.TabelaFoto.AddAsync(model);
            return await context.SaveChangesAsync() > 0 ?
                (model, "Foto cadastrada com sucesso", 201) :
                (null, "Nao foi possivel cadastrar a foto", 500);
        }
        catch (DbUpdateException ex)
        {
            return (null, ex.ToString(), 500);
        }
    }
}
