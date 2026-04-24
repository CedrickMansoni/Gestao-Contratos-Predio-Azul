using GC.PA.C03.Aplicacao.CasosUso.ImovelUseCase.DTOs;
using GC.PA.C04.Dominio.Interfaces;

namespace GC.PA.C03.Aplicacao.CasosUso.ImovelUseCase.Command;

public class CadastrarImovel(ICadastrarRepositorio<ImovelModel> cadastrar)
{
    public async Task<(CadastrarImovelDTO? dados, string mensagem, int codigo)> Executar(CadastrarImovelDTO dto)
    {
        var model = new ImovelModel
        {
            Descricao = dto.ImovelDescricao,
            Tipologia = dto.ImovelTipologia,
            Preco = dto.ImovelPreco,
            IdFuncionario = dto.ImovelIdFuncionario,
            IdTipoImovel = dto.ImovelIdTipoImovel
        };
        var (dado, mensagem, codigo) = await cadastrar.CadastrarAsync(model);
        if (dado is null) return (null, mensagem, codigo);
        return (dto, mensagem, codigo);
    }
}
