namespace GC.PA.C03.Aplicacao.CasosUso.ContratoUseCase.DTOs;

public class ContratoDTO
{
    public int ContratoId { get; set; }
    public DateTime ContratoDataInicio { get; set; }
    public DateTime ContratoDataFinal { get; set; }
    public DateTime? ContratoDataAssinatura { get; set; }
    public int ContratoIdFuncionario { get; set; }
    public string ContratoFuncionario { get; set; } = string.Empty;
    public int ContratoIdImovel { get; set; }
    public string ContratoImovel { get; set; } = string.Empty;
    public int ContratoIdInquilino { get; set; }
    public string ContratoInquilino { get; set; } = string.Empty;
}
