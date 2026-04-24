namespace GC.PA.C03.Aplicacao.CasosUso.InquilinoUseCase.DTOs;

public class InquilinoDTO
{
    public int InquilinoId { get; set; }
    public string InquilinoNome { get; set; } = string.Empty;
    public string InquilinoTelefone { get; set; } = string.Empty;
    public bool InquilinoEstado { get; set; }
}
