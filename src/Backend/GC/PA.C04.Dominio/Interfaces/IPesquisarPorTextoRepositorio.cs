namespace GC.PA.C04.Dominio.Interfaces;

public interface IPesquisarPorTextoRepositorio<T>
{
    Task<(IEnumerable<T> dados, string mensagem, int codigo)> PesquisarPorTextoAsync(string texto, int pagina = 1, int quantidade = 20);
}
