using System;

namespace GC.PA.C04.Dominio.Interfaces;

public interface ICadastrarRepositorio<T>
{
    Task<(T? dado, string mensagem, int codigo)> CadastrarAsync(T model);
}
