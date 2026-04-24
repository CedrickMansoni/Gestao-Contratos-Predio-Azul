using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GC.PA.C04.Dominio.E04_imovel;

[Table("t04_imovel")]
public class ImovelModel
{
    [Column("id")]
    public int Id { get; set; }

    [Column("descricao")]
    public string Descricao { get; set; } = string.Empty;

    [Column("tipologia")]
    public string Tipologia { get; set; } = string.Empty;

    [Column("preco")]
    public decimal Preco { get; set; }

    [Column("estado")]
    public bool Estado { get; set; } = true;

    [Column("id_funcionario")]
    public int IdFuncionario { get; set; }

    [Column("id_tipo_imovel")]
    public int IdTipoImovel { get; set; }

    // Navegação
    public FuncionarioModel Funcionario { get; set; } = null!;
    public TipoImovelModel TipoImovel { get; set; } = null!;
    public ICollection<ContratoModel> Contratos { get; set; } = [];
    public ICollection<FotoModel> Fotos { get; set; } = [];
}
