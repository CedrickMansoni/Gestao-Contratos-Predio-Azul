using System;
using GC.PA.C03.Aplicacao.CasosUso.FuncionarioUseCase.DTOs;
using GC.PA.C03.Aplicacao.CasosUso.Servico.IPasswordService;
using GC.PA.C03.Aplicacao.CasosUso.Servico.ISmsService;
using GC.PA.C04.Dominio.Interfaces;

namespace GC.PA.C03.Aplicacao.CasosUso.FuncionarioUseCase.Command;

public class CadastrarFuncionario(
    IPesquisarTelefoneRepositorio<FuncionarioModel> pesquisar,
    ICadastrarRepositorio<FuncionarioModel> cadastrar,
    IPasswordCreate gerarSenha,
    IPasswordHash criptoSenha,
    ISmsService sms)
{
    public async Task<(CadastrarFuncionarioDTO? dados, string mensagem, int codigo)> Executar(CadastrarFuncionarioDTO dto)
    {
        var usuario = await pesquisar.PesquisarAsync(dto.FuncionarioTelefone);
        if (usuario is not null) return (null, "Funcionario que pretende cadastrar já existe", 409);

        string senha = await gerarSenha.GenerateAsync();
        var(senhaHash, saltHash) = await criptoSenha.HashAsync(senha);

        var model = new FuncionarioModel
        {
            Nome = dto.FuncionarioNome,
            Telefone = dto.FuncionarioTelefone,
            IdPerfil = dto.FuncionarioIdPerfil,
            Senha = senhaHash,
            Salt = saltHash
        };

        var (dado, mensagem, codigo) = await cadastrar.CadastrarAsync(model);
        if (dado is null)
            return (null, mensagem, codigo);

        string texto = $"Caro sr(a) {model.Nome}, foste cadastrado na plataforma do predio azul, acesse o sistema no link: www.predioazul.com, use a seguinte credencial: Telefone : {model.Telefone} e Senha : {senha}";

        var smsResponse = await sms.EnviarAsync(model.Telefone, texto, "101010101010");

        return (dto, mensagem, codigo);
    }
}
