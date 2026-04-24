using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GC.PA.C04.Dominio.E10_foto;

[Table("t10_foto")]
public class FotoModel
{
    [Column("id")]
    public int Id { get; set; }

    [Column("id_imovel")]
    public int IdImovel { get; set; }

    [Column("ficheiro")]
    public string Ficheiro { get; set; } = string.Empty;

    // Navegação
    public ImovelModel Imovel { get; set; } = null!;
}
