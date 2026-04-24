using System.ComponentModel.DataAnnotations;

namespace GC.PA.C03.Aplicacao.CasosUso.RespostaUseCase.DTOs;

public class ActualizarRespostaDTO
{
    [Required(ErrorMessage = "Informe a resposta")]
    public string RespostaTexto { get; set; } = string.Empty;

    [Required(ErrorMessage = "Selecione a solicitacao")]
    public int RespostaIdSolicitacao { get; set; }

    [Required(ErrorMessage = "Selecione o funcionario")]
    public int RespostaIdFuncionario { get; set; }
}
