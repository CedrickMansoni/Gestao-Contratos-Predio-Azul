using System;
using System.ComponentModel.Design.Serialization;
using GC.PA.C02.Infra.Data;
using GC.PA.C04.Dominio.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GC.PA.C02.Infra.Repositorios.E02_Funcionario;

public class CadastrarFuncionarioRepositorio(PADbContext context) : ICadastrarRepositorio<FuncionarioModel>
{
    public async Task<(FuncionarioModel? dado, string mensagem, int codigo)> CadastrarAsync(FuncionarioModel model)
    {
        try
        {
            await context.TabelaFuncionario.AddAsync(model);
            return await context.SaveChangesAsync() > 0 ? 
                (model, "Funcionario cadastrado com sucesso", 201) : 
                (null, "Nao foi possivel cadastrar o funcionario", 500);
        }
        catch (DbUpdateException ex)
        {
            return (null, ex.ToString(), 500);
        }
    }
}
