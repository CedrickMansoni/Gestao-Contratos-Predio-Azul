using GC.PA.C04.Dominio.Interfaces;

namespace GC.PA.C03.Aplicacao.CasosUso.TipoImovelUseCase.Command;

public class RemoverTipoImovel(IRemoverRepositorio remover)
{
    public async Task<(string mensagem, int codigo)> Executar(int id) =>
        await remover.RemoverAsync(id);
}
