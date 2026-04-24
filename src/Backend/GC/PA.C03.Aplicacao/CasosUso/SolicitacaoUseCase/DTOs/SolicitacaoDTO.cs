namespace GC.PA.C03.Aplicacao.CasosUso.SolicitacaoUseCase.DTOs;

public class SolicitacaoDTO
{
    public int SolicitacaoId { get; set; }
    public string SolicitacaoNome { get; set; } = string.Empty;
    public string SolicitacaoTelefone { get; set; } = string.Empty;
    public DateTime SolicitacaoData { get; set; }
    public string SolicitacaoEstado { get; set; } = string.Empty;
}
