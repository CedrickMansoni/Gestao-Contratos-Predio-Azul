using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GC.PA.C04.Dominio.E05_inquilino;

[Table("t05_inquilino")]
public class InquilinoModel
{
    [Column("id")]
    public int Id { get; set; }

    [Column("nome")]
    public string Nome { get; set; } = string.Empty;

    [Column("telefone")]
    public string Telefone { get; set; } = string.Empty;

    [Column("senha")]
    public string Senha { get; set; } = string.Empty;

    [Column("salt")]
    public string Salt { get; set; } = string.Empty;

    [Column("estado")]
    public bool Estado { get; set; } = true;

    // Navegação
    public ICollection<ContratoModel> Contratos { get; set; } = [];
    public ICollection<SmsModel> Sms { get; set; } = [];
}
