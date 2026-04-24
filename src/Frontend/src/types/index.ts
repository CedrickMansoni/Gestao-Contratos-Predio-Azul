// ─── Auth ─────────────────────────────────────────────────────────────────

export interface LoginRequest {
    telefone: string
    senha: string
}

export interface LoginResponse {
    usuarioId: number
    nome: string
    telefone: string
    perfil: string
    tipoUsuario: string
    token: string
}

export interface AuthUser extends LoginResponse { }

// ─── API wrapper ──────────────────────────────────────────────────────────

export interface ApiResponse<T> {
    dados: T | null
    mensagem: string
    codigo: number
}

// ─── Perfil ───────────────────────────────────────────────────────────────

export interface PerfilDTO {
    perfilId: number
    perfilDescricao: string
}

export interface CadastrarPerfilDTO {
    perfilDescricao: string
}

export interface ActualizarPerfilDTO {
    perfilDescricao: string
}

// ─── TipoImovel ───────────────────────────────────────────────────────────

export interface TipoImovelDTO {
    tipoImovelId: number
    tipoImovelDescricao: string
}

export interface CadastrarTipoImovelDTO {
    tipoImovelDescricao: string
}

export interface ActualizarTipoImovelDTO {
    tipoImovelDescricao: string
}

// ─── Funcionario ──────────────────────────────────────────────────────────

export interface FuncionarioDTO {
    funcionarioId: number
    funcionarioNome: string
    funcionarioTelefone: string
    funcionarioEstado: boolean
    funcionarioIdPerfil: number
    funcionarioPerfil: string
}

export interface CadastrarFuncionarioDTO {
    funcionarioNome: string
    funcionarioTelefone: string
    funcionarioIdPerfil: number
}

export interface ActualizarFuncionarioDTO {
    funcionarioNome: string
    funcionarioTelefone: string
    funcionarioEstado: boolean
    funcionarioIdPerfil: number
}

// ─── Inquilino ────────────────────────────────────────────────────────────

export interface InquilinoDTO {
    inquilinoId: number
    inquilinoNome: string
    inquilinoTelefone: string
    inquilinoEstado: boolean
}

export interface CadastrarInquilinoDTO {
    inquilinoNome: string
    inquilinoTelefone: string
}

export interface ActualizarInquilinoDTO {
    inquilinoNome: string
    inquilinoTelefone: string
    inquilinoEstado: boolean
}

// ─── Imovel ───────────────────────────────────────────────────────────────

export interface ImovelDTO {
    imovelId: number
    imovelDescricao: string
    imovelTipologia: string
    imovelPreco: number
    imovelEstado: boolean
    imovelIdFuncionario: number
    imovelFuncionario: string
    imovelIdTipoImovel: number
    imovelTipoImovel: string
}

export interface CadastrarImovelDTO {
    imovelDescricao: string
    imovelTipologia: string
    imovelPreco: number
    imovelIdFuncionario: number
    imovelIdTipoImovel: number
}

export interface ActualizarImovelDTO {
    imovelDescricao: string
    imovelTipologia: string
    imovelPreco: number
    imovelEstado: boolean
    imovelIdFuncionario: number
    imovelIdTipoImovel: number
}

// ─── Solicitacao ──────────────────────────────────────────────────────────

export interface SolicitacaoDTO {
    solicitacaoId: number
    solicitacaoNome: string
    solicitacaoTelefone: string
    solicitacaoData: string
    solicitacaoEstado: string
}

export interface CadastrarSolicitacaoDTO {
    solicitacaoNome: string
    solicitacaoTelefone: string
}

export interface ActualizarSolicitacaoDTO {
    solicitacaoNome: string
    solicitacaoTelefone: string
    solicitacaoEstado: string
}

// ─── Contrato ─────────────────────────────────────────────────────────────

export interface ContratoDTO {
    contratoId: number
    contratoDataInicio: string
    contratoDataFinal: string
    contratoDataAssinatura: string | null
    contratoIdFuncionario: number
    contratoFuncionario: string
    contratoIdImovel: number
    contratoImovel: string
    contratoIdInquilino: number
    contratoInquilino: string
}

export interface CadastrarContratoDTO {
    contratoDataInicio: string
    contratoDataFinal: string
    contratoDataAssinatura?: string | null
    contratoIdFuncionario: number
    contratoIdImovel: number
    contratoIdInquilino: number
}

export interface ActualizarContratoDTO {
    contratoDataInicio: string
    contratoDataFinal: string
    contratoDataAssinatura?: string | null
    contratoIdFuncionario: number
    contratoIdImovel: number
    contratoIdInquilino: number
}

// ─── SMS ──────────────────────────────────────────────────────────────────

export interface SmsDTO {
    smsId: number
    smsMensagem: string
    smsEstado: boolean
    smsData: string
    smsIdFuncionario: number
    smsFuncionario: string
    smsIdInquilino: number
    smsInquilino: string
}

export interface CadastrarSmsDTO {
    smsMensagem: string
    smsIdFuncionario: number
    smsIdInquilino: number
}

export interface ActualizarSmsDTO {
    smsMensagem: string
    smsEstado: boolean
    smsIdFuncionario: number
    smsIdInquilino: number
}

// ─── Resposta ─────────────────────────────────────────────────────────────

export interface RespostaDTO {
    respostaId: number
    respostaTexto: string
    respostaIdSolicitacao: number
    respostaIdFuncionario: number
    respostaFuncionario: string
}

export interface CadastrarRespostaDTO {
    respostaTexto: string
    respostaIdSolicitacao: number
    respostaIdFuncionario: number
}

export interface ActualizarRespostaDTO {
    respostaTexto: string
    respostaIdSolicitacao: number
    respostaIdFuncionario: number
}
