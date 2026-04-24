namespace GC.PA.C03.Aplicacao.CasosUso.FuncionarioUseCase.DTOs;

public class FuncionarioDTO
{
    public int FuncionarioId { get; set; }
    public string FuncionarioNome { get; set; } = string.Empty;
    public string FuncionarioTelefone { get; set; } = string.Empty;
    public bool FuncionarioEstado { get; set; }
    public int FuncionarioIdPerfil { get; set; }
    public string FuncionarioPerfil { get; set; } = string.Empty;
}
