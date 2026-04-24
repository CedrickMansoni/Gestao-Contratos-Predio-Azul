using System.ComponentModel.DataAnnotations;

namespace GC.PA.C03.Aplicacao.CasosUso.FuncionarioUseCase.DTOs;

public class ActualizarFuncionarioDTO
{
    [Required(ErrorMessage = "Informe o nome do funcionario")]
    public string FuncionarioNome { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe o numero de telefone do funcionario")]
    [MaxLength(9)]
    public string FuncionarioTelefone { get; set; } = string.Empty;

    public bool FuncionarioEstado { get; set; } = true;

    [Required(ErrorMessage = "Selecione o perfil do funcionario")]
    public int FuncionarioIdPerfil { get; set; }
}
