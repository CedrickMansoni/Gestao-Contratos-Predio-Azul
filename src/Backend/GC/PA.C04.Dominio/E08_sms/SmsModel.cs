using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GC.PA.C04.Dominio.E08_sms;

[Table("t08_sms")]
public class SmsModel
{
    [Column("id")]
    public int Id { get; set; }

    [Column("mensagem")]
    public string Mensagem { get; set; } = string.Empty;

    [Column("estado")]
    public bool Estado { get; set; } = true;

    [Column("data")]
    public DateTime Data { get; set; } = DateTime.UtcNow;

    [Column("id_funcionario")]
    public int IdFuncionario { get; set; }

    [Column("id_inquilino")]
    public int IdInquilino { get; set; }

    // Navegação
    public FuncionarioModel Funcionario { get; set; } = null!;
    public InquilinoModel Inquilino { get; set; } = null!;
}
