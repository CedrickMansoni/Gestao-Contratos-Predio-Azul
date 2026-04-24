using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GC.PA.C04.Dominio.E06_solicitacao;

[Table("t06_solicitacao")]
public class SolicitacaoModel
{
    [Column("id")]
    public int Id { get; set; }

    [Column("nome")]
    public string Nome { get; set; } = string.Empty;

    [Column("telefone")]
    public string Telefone { get; set; } = string.Empty;

    [Column("data")]
    public DateTime Data { get; set; } = DateTime.UtcNow;

    [Column("estado")]
    public string Estado { get; set; } = "pendente";

    // Navegação
    public ICollection<RespostaModel> Respostas { get; set; } = [];
}
