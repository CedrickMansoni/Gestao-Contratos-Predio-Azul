using GC.PA.C02.Infra.Data;
using GC.PA.C04.Dominio.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GC.PA.C02.Infra.Repositorios.E05_inquilino;

public class ActualizarInquilinoRepositorio(PADbContext context) : IActualizarRepositorio<InquilinoModel>
{
    public async Task<(InquilinoModel? dado, string mensagem, int codigo)> ActualizarAsync(int id, InquilinoModel model)
    {
        try
        {
            var inquilino = await context.TabelaInquilino.FindAsync(id);
            if (inquilino is null)
                return (null, "Inquilino nao encontrado", 404);

            inquilino.Nome = model.Nome;
            inquilino.Telefone = model.Telefone;
            inquilino.Senha = model.Senha;
            inquilino.Salt = model.Salt;
            inquilino.Estado = model.Estado;

            return await context.SaveChangesAsync() > 0 ?
                (inquilino, "Inquilino actualizado com sucesso", 200) :
                (null, "Nao foi possivel actualizar o inquilino", 500);
        }
        catch (DbUpdateException ex)
        {
            return (null, ex.ToString(), 500);
        }
    }
}
