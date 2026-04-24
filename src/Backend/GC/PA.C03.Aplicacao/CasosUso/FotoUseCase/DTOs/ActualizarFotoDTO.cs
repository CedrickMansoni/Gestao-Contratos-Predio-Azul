using System.ComponentModel.DataAnnotations;

namespace GC.PA.C03.Aplicacao.CasosUso.FotoUseCase.DTOs;

public class ActualizarFotoDTO
{
    [Required(ErrorMessage = "Selecione o imovel")]
    public int FotoIdImovel { get; set; }

    [Required(ErrorMessage = "Informe o ficheiro da foto")]
    [MaxLength(255)]
    public string FotoFicheiro { get; set; } = string.Empty;
}
