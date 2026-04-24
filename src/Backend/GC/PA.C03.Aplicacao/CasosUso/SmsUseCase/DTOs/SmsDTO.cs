namespace GC.PA.C03.Aplicacao.CasosUso.SmsUseCase.DTOs;

public class SmsDTO
{
    public int SmsId { get; set; }
    public string SmsMensagem { get; set; } = string.Empty;
    public bool SmsEstado { get; set; }
    public DateTime SmsData { get; set; }
    public int SmsIdFuncionario { get; set; }
    public string SmsFuncionario { get; set; } = string.Empty;
    public int SmsIdInquilino { get; set; }
    public string SmsInquilino { get; set; } = string.Empty;
}
