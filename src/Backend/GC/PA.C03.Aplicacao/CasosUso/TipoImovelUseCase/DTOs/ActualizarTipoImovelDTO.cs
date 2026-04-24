using System.ComponentModel.DataAnnotations;

namespace GC.PA.C03.Aplicacao.CasosUso.TipoImovelUseCase.DTOs;

public class ActualizarTipoImovelDTO
{
    [Required(ErrorMessage = "Informe a descricao do tipo de imovel")]
    [MaxLength(100)]
    public string TipoImovelDescricao { get; set; } = string.Empty;
}
