namespace GC.PA.C03.Aplicacao.CasosUso.ImovelUseCase.DTOs;

public class ImovelDTO
{
    public int ImovelId { get; set; }
    public string ImovelDescricao { get; set; } = string.Empty;
    public string ImovelTipologia { get; set; } = string.Empty;
    public decimal ImovelPreco { get; set; }
    public bool ImovelEstado { get; set; }
    public int ImovelIdFuncionario { get; set; }
    public string ImovelFuncionario { get; set; } = string.Empty;
    public int ImovelIdTipoImovel { get; set; }
    public string ImovelTipoImovel { get; set; } = string.Empty;
}
