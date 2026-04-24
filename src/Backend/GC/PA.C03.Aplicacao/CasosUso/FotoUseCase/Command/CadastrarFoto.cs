using GC.PA.C03.Aplicacao.CasosUso.FotoUseCase.DTOs;
using GC.PA.C04.Dominio.Interfaces;

namespace GC.PA.C03.Aplicacao.CasosUso.FotoUseCase.Command;

public class CadastrarFoto(ICadastrarRepositorio<FotoModel> cadastrar)
{
    public async Task<(CadastrarFotoDTO? dados, string mensagem, int codigo)> Executar(CadastrarFotoDTO dto)
    {
        var model = new FotoModel
        {
            IdImovel = dto.FotoIdImovel,
            Ficheiro = dto.FotoFicheiro
        };
        var (dado, mensagem, codigo) = await cadastrar.CadastrarAsync(model);
        if (dado is null) return (null, mensagem, codigo);
        return (dto, mensagem, codigo);
    }
}
