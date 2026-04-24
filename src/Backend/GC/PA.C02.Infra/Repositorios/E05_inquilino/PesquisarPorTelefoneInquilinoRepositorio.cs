using GC.PA.C02.Infra.Data;
using GC.PA.C04.Dominio.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GC.PA.C02.Infra.Repositorios.E05_inquilino;

public class PesquisarPorTelefoneInquilinoRepositorio(PADbContext context) : IPesquisarTelefoneRepositorio<InquilinoModel>
{
    public async Task<InquilinoModel?> PesquisarAsync(string numero)
    {
        return await context.TabelaInquilino.FirstOrDefaultAsync(x => x.Telefone == numero);
    }
}
