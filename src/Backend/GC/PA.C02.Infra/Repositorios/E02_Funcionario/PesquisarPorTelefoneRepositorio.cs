using System;
using GC.PA.C02.Infra.Data;
using GC.PA.C04.Dominio.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GC.PA.C02.Infra.Repositorios.E02_Funcionario;

public class PesquisarPorTelefoneRepositorio(PADbContext context) : IPesquisarTelefoneRepositorio<FuncionarioModel>
{
    public async Task<FuncionarioModel?> PesquisarAsync(string numero)
    {
        return await context.TabelaFuncionario.FirstOrDefaultAsync(x => x.Telefone == numero);
    }
}
