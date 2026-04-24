namespace GC.PA.C04.Dominio.Interfaces;

public interface IPesquisarTodosRepositorio<T>
{
    Task<(IEnumerable<T> dados, string mensagem, int codigo)> PesquisarTodosAsync(int pagina = 1, int quantidade = 20);
}
