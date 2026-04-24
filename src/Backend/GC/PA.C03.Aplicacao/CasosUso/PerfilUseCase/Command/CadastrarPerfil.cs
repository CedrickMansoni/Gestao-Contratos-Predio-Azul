using GC.PA.C03.Aplicacao.CasosUso.PerfilUseCase.DTOs;
using GC.PA.C04.Dominio.Interfaces;

namespace GC.PA.C03.Aplicacao.CasosUso.PerfilUseCase.Command;

public class CadastrarPerfil(ICadastrarRepositorio<PerfilModel> cadastrar)
{
    public async Task<(CadastrarPerfilDTO? dados, string mensagem, int codigo)> Executar(CadastrarPerfilDTO dto)
    {
        var model = new PerfilModel { Descricao = dto.PerfilDescricao };
        var (dado, mensagem, codigo) = await cadastrar.CadastrarAsync(model);
        if (dado is null) return (null, mensagem, codigo);
        return (dto, mensagem, codigo);
    }
}
