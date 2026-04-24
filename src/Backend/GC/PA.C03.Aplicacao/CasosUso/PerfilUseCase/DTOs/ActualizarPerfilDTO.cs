using System.ComponentModel.DataAnnotations;

namespace GC.PA.C03.Aplicacao.CasosUso.PerfilUseCase.DTOs;

public class ActualizarPerfilDTO
{
    [Required(ErrorMessage = "Informe a descricao do perfil")]
    [MaxLength(100)]
    public string PerfilDescricao { get; set; } = string.Empty;
}
