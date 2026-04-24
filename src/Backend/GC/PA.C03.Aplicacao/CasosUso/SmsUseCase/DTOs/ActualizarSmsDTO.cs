using System.ComponentModel.DataAnnotations;

namespace GC.PA.C03.Aplicacao.CasosUso.SmsUseCase.DTOs;

public class ActualizarSmsDTO
{
    [Required(ErrorMessage = "Informe a mensagem")]
    public string SmsMensagem { get; set; } = string.Empty;

    public bool SmsEstado { get; set; } = true;

    [Required(ErrorMessage = "Selecione o funcionario")]
    public int SmsIdFuncionario { get; set; }

    [Required(ErrorMessage = "Selecione o inquilino")]
    public int SmsIdInquilino { get; set; }
}
