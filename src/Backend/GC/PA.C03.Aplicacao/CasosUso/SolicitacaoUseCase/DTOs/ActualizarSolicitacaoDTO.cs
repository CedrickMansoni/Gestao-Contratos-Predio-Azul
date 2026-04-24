using System.ComponentModel.DataAnnotations;

namespace GC.PA.C03.Aplicacao.CasosUso.SolicitacaoUseCase.DTOs;

public class ActualizarSolicitacaoDTO
{
    [Required(ErrorMessage = "Informe o nome do solicitante")]
    [MaxLength(150)]
    public string SolicitacaoNome { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe o telefone do solicitante")]
    [MaxLength(20)]
    public string SolicitacaoTelefone { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe o estado da solicitacao")]
    [MaxLength(20)]
    public string SolicitacaoEstado { get; set; } = "pendente";
}
