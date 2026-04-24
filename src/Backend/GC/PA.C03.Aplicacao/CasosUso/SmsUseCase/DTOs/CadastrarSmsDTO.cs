using System.ComponentModel.DataAnnotations;

namespace GC.PA.C03.Aplicacao.CasosUso.SmsUseCase.DTOs;

public class CadastrarSmsDTO
{
    [Required(ErrorMessage = "Informe a mensagem")]
    public string SmsMensagem { get; set; } = string.Empty;

    [Required(ErrorMessage = "Selecione o funcionario")]
    public int SmsIdFuncionario { get; set; }

    [Required(ErrorMessage = "Selecione o inquilino")]
    public int SmsIdInquilino { get; set; }
}
