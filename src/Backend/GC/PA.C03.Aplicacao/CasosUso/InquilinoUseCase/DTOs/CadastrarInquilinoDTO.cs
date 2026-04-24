using System.ComponentModel.DataAnnotations;

namespace GC.PA.C03.Aplicacao.CasosUso.InquilinoUseCase.DTOs;

public class CadastrarInquilinoDTO
{
    [Required(ErrorMessage = "Informe o nome do inquilino")]
    public string InquilinoNome { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe o numero de telefone do inquilino")]
    [MaxLength(20)]
    public string InquilinoTelefone { get; set; } = string.Empty;
}
