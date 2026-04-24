using GC.PA.C03.Aplicacao.CasosUso.InquilinoUseCase.DTOs;
using GC.PA.C03.Aplicacao.CasosUso.Servico.IPasswordService;
using GC.PA.C03.Aplicacao.CasosUso.Servico.ISmsService;
using GC.PA.C04.Dominio.Interfaces;

namespace GC.PA.C03.Aplicacao.CasosUso.InquilinoUseCase.Command;

public class CadastrarInquilino(
    IPesquisarTelefoneRepositorio<InquilinoModel> pesquisar,
    ICadastrarRepositorio<InquilinoModel> cadastrar,
    IPasswordCreate gerarSenha,
    IPasswordHash criptoSenha,
    ISmsService sms)
{
    public async Task<(CadastrarInquilinoDTO? dados, string mensagem, int codigo)> Executar(CadastrarInquilinoDTO dto)
    {
        var existente = await pesquisar.PesquisarAsync(dto.InquilinoTelefone);
        if (existente is not null) return (null, "Inquilino que pretende cadastrar já existe", 409);

        string senha = await gerarSenha.GenerateAsync();
        var (senhaHash, saltHash) = await criptoSenha.HashAsync(senha);

        var model = new InquilinoModel
        {
            Nome = dto.InquilinoNome,
            Telefone = dto.InquilinoTelefone,
            Senha = senhaHash,
            Salt = saltHash
        };

        var (dado, mensagem, codigo) = await cadastrar.CadastrarAsync(model);
        if (dado is null) return (null, mensagem, codigo);

        string texto = $"Caro sr(a) {model.Nome}, foste cadastrado na plataforma do predio azul, acesse o sistema no link: www.predioazul.com, use a seguinte credencial: Telefone : {model.Telefone} e Senha : {senha}";
        await sms.EnviarAsync(model.Telefone, texto, "101010101010");

        return (dto, mensagem, codigo);
    }
}
