using System.ComponentModel.DataAnnotations;

namespace GC.PA.C03.Aplicacao.CasosUso.ContratoUseCase.DTOs;

public class ActualizarContratoDTO
{
    [Required(ErrorMessage = "Informe a data de inicio do contrato")]
    public DateTime ContratoDataInicio { get; set; }

    [Required(ErrorMessage = "Informe a data final do contrato")]
    public DateTime ContratoDataFinal { get; set; }

    public DateTime? ContratoDataAssinatura { get; set; }

    [Required(ErrorMessage = "Selecione o funcionario responsavel")]
    public int ContratoIdFuncionario { get; set; }

    [Required(ErrorMessage = "Selecione o imovel")]
    public int ContratoIdImovel { get; set; }

    [Required(ErrorMessage = "Selecione o inquilino")]
    public int ContratoIdInquilino { get; set; }
}
