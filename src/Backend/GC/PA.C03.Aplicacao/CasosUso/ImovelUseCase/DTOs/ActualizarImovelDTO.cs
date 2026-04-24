using System.ComponentModel.DataAnnotations;

namespace GC.PA.C03.Aplicacao.CasosUso.ImovelUseCase.DTOs;

public class ActualizarImovelDTO
{
    [Required(ErrorMessage = "Informe a descricao do imovel")]
    public string ImovelDescricao { get; set; } = string.Empty;

    [MaxLength(50)]
    public string ImovelTipologia { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe o preco do imovel")]
    public decimal ImovelPreco { get; set; }

    public bool ImovelEstado { get; set; } = true;

    [Required(ErrorMessage = "Selecione o funcionario responsavel")]
    public int ImovelIdFuncionario { get; set; }

    [Required(ErrorMessage = "Selecione o tipo de imovel")]
    public int ImovelIdTipoImovel { get; set; }
}
