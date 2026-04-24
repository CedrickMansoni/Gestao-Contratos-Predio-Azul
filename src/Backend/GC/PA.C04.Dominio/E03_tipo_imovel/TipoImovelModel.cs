using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GC.PA.C04.Dominio.E03_tipo_imovel;

[Table("t03_tipo_imovel")]
public class TipoImovelModel
{
    [Column("id")]
    public int Id { get; set; }

    [Column("descricao")]
    public string Descricao { get; set; } = string.Empty;

    // Navegação
    public ICollection<ImovelModel> Imoveis { get; set; } = [];
}
