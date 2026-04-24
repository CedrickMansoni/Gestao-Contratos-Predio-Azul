namespace GC.PA.C03.Aplicacao.CasosUso.RespostaUseCase.DTOs;

public class RespostaDTO
{
    public int RespostaId { get; set; }
    public string RespostaTexto { get; set; } = string.Empty;
    public int RespostaIdSolicitacao { get; set; }
    public int RespostaIdFuncionario { get; set; }
    public string RespostaFuncionario { get; set; } = string.Empty;
}
