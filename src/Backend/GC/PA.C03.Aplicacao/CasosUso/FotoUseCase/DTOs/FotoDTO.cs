namespace GC.PA.C03.Aplicacao.CasosUso.FotoUseCase.DTOs;

public class FotoDTO
{
    public int FotoId { get; set; }
    public int FotoIdImovel { get; set; }
    public string FotoImovel { get; set; } = string.Empty;
    public string FotoFicheiro { get; set; } = string.Empty;
}
