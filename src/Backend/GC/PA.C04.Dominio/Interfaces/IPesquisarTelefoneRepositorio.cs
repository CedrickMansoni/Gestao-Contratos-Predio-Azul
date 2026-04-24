using System;

namespace GC.PA.C04.Dominio.Interfaces;

public interface IPesquisarTelefoneRepositorio<T>
{
    Task<T?> PesquisarAsync(string numero); 
}
