using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GC.PA.C04.Dominio.E02_Funcionario;

[Table("t02_funcionario")]
public class FuncionarioModel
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

    [Column("id_perfil")]
    public int IdPerfil { get; set; }

    // Navegação
    public PerfilModel Perfil { get; set; } = null!;
    public ICollection<ImovelModel> Imoveis { get; set; } = [];
    public ICollection<ContratoModel> Contratos { get; set; } = [];
    public ICollection<SmsModel> Sms { get; set; } = [];
    public ICollection<RespostaModel> Respostas { get; set; } = [];
}
