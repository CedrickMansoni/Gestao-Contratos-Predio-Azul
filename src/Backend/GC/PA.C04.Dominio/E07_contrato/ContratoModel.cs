using System.ComponentModel.DataAnnotations.Schema;

namespace GC.PA.C04.Dominio.E07_contrato;

[Table("t07_contrato")]
public class ContratoModel
{
    [Column("id")]
    public int Id { get; set; }

    [Column("data_inicio")]
    public DateTime DataInicio { get; set; }

    [Column("data_final")]
    public DateTime DataFinal { get; set; }

    [Column("data_assinatura")]
    public DateTime? DataAssinatura { get; set; } = DateTime.UtcNow;

    [Column("id_funcionario")]
    public int IdFuncionario { get; set; }

    [Column("id_movel")]
    public int IdImovel { get; set; }

    [Column("id_inquilino")]
    public int IdInquilino { get; set; }

    // Navegação
    public FuncionarioModel Funcionario { get; set; } = null!;
    public ImovelModel Imovel { get; set; } = null!;
    public InquilinoModel Inquilino { get; set; } = null!;
}
