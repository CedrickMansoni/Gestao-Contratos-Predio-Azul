namespace GC.PA.C04.Dominio.Interfaces;

public interface IActualizarRepositorio<T>
{
    Task<(T? dado, string mensagem, int codigo)> ActualizarAsync(int id, T model);
}
