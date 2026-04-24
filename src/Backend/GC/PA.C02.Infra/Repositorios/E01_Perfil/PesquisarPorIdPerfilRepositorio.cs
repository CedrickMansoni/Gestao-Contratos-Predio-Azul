using GC.PA.C02.Infra.Data;
using GC.PA.C04.Dominio.Interfaces;

namespace GC.PA.C02.Infra.Repositorios.E01_Perfil;

public class PesquisarPorIdPerfilRepositorio(PADbContext context) : IPesquisarPorIdRepositorio<PerfilModel>
{
    public async Task<(PerfilModel? dado, string mensagem, int codigo)> PesquisarPorIdAsync(int id, int pagina = 1, int quantidade = 20)
    {
        try
        {
            var perfil = await context.TabelaPerfil.FindAsync(id);
            return perfil is not null ?
                (perfil, "Perfil encontrado com sucesso", 200) :
                (null, "Perfil nao encontrado", 404);
        }
        catch (Exception ex)
        {
            return (null, ex.ToString(), 500);
        }
    }
}
