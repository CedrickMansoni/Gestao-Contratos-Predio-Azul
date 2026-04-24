
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GC.PA.C04.Dominio.E01_Perfil;

[Table("t01_perfil")]
public class PerfilModel
{
    [Column("id")]
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("descricao")]
    public string Descricao { get; set; } = string.Empty;

    // Navegação
    public ICollection<FuncionarioModel> Funcionarios { get; set; } = [];
}
