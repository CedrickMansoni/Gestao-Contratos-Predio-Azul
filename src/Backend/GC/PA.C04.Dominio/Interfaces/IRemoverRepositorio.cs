namespace GC.PA.C04.Dominio.Interfaces;

public interface IRemoverRepositorio
{
    Task<(string mensagem, int codigo)> RemoverAsync(int id);
}
