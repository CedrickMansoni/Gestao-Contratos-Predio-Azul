using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GC.PA.C04.Dominio.E09_resposta;

[Table("t09_resposta")]
public class RespostaModel
{
    [Column("id")]
    public int Id { get; set; }

    [Column("resposta")]
    public string Resposta { get; set; } = string.Empty;

    [Column("id_solicitacao")]
    public int IdSolicitacao { get; set; }

    [Column("id_funcionario")]
    public int IdFuncionario { get; set; }

    // Navegação
    public SolicitacaoModel Solicitacao { get; set; } = null!;
    public FuncionarioModel Funcionario { get; set; } = null!;
}
