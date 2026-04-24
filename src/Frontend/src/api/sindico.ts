import client from './client'
import type {
    ApiResponse,
    PerfilDTO, CadastrarPerfilDTO, ActualizarPerfilDTO,
    TipoImovelDTO, CadastrarTipoImovelDTO, ActualizarTipoImovelDTO,
    ImovelDTO, CadastrarImovelDTO, ActualizarImovelDTO,
    ContratoDTO, CadastrarContratoDTO, ActualizarContratoDTO,
    SmsDTO, CadastrarSmsDTO, ActualizarSmsDTO,
    RespostaDTO, CadastrarRespostaDTO, ActualizarRespostaDTO,
} from '../types'

// ─── Perfis ───────────────────────────────────────────────────────────────

export const getPerfis = (pagina = 1, quantidade = 50) =>
    client.get<ApiResponse<PerfilDTO[]>>(`/sindico/perfil?pagina=${pagina}&quantidade=${quantidade}`)
export const createPerfil = (data: CadastrarPerfilDTO) =>
    client.post<ApiResponse<PerfilDTO>>('/sindico/perfil', data)
export const updatePerfil = (id: number, data: ActualizarPerfilDTO) =>
    client.put<ApiResponse<PerfilDTO>>(`/sindico/perfil/${id}`, data)
export const deletePerfil = (id: number) =>
    client.delete<ApiResponse<null>>(`/sindico/perfil/${id}`)

// ─── Tipos de Imóvel ──────────────────────────────────────────────────────

export const getTiposImovel = (pagina = 1, quantidade = 50) =>
    client.get<ApiResponse<TipoImovelDTO[]>>(`/sindico/tipoimovel?pagina=${pagina}&quantidade=${quantidade}`)
export const createTipoImovel = (data: CadastrarTipoImovelDTO) =>
    client.post<ApiResponse<TipoImovelDTO>>('/sindico/tipoimovel', data)
export const updateTipoImovel = (id: number, data: ActualizarTipoImovelDTO) =>
    client.put<ApiResponse<TipoImovelDTO>>(`/sindico/tipoimovel/${id}`, data)
export const deleteTipoImovel = (id: number) =>
    client.delete<ApiResponse<null>>(`/sindico/tipoimovel/${id}`)

// ─── Imóveis ──────────────────────────────────────────────────────────────

export const getImoveis = (pagina = 1, quantidade = 20) =>
    client.get<ApiResponse<ImovelDTO[]>>(`/sindico/imovel?pagina=${pagina}&quantidade=${quantidade}`)
export const getImovel = (id: number) =>
    client.get<ApiResponse<ImovelDTO>>(`/sindico/imovel/${id}`)
export const searchImoveis = (texto: string) =>
    client.get<ApiResponse<ImovelDTO[]>>(`/sindico/imovel/pesquisar/${encodeURIComponent(texto)}`)
export const createImovel = (data: CadastrarImovelDTO) =>
    client.post<ApiResponse<ImovelDTO>>('/sindico/imovel', data)
export const updateImovel = (id: number, data: ActualizarImovelDTO) =>
    client.put<ApiResponse<ImovelDTO>>(`/sindico/imovel/${id}`, data)
export const deleteImovel = (id: number) =>
    client.delete<ApiResponse<null>>(`/sindico/imovel/${id}`)

// ─── Contratos ────────────────────────────────────────────────────────────

export const getContratos = (pagina = 1, quantidade = 20) =>
    client.get<ApiResponse<ContratoDTO[]>>(`/sindico/contrato?pagina=${pagina}&quantidade=${quantidade}`)
export const getContrato = (id: number) =>
    client.get<ApiResponse<ContratoDTO>>(`/sindico/contrato/${id}`)
export const createContrato = (data: CadastrarContratoDTO) =>
    client.post<ApiResponse<ContratoDTO>>('/sindico/contrato', data)
export const updateContrato = (id: number, data: ActualizarContratoDTO) =>
    client.put<ApiResponse<ContratoDTO>>(`/sindico/contrato/${id}`, data)
export const deleteContrato = (id: number) =>
    client.delete<ApiResponse<null>>(`/sindico/contrato/${id}`)

// ─── SMS ──────────────────────────────────────────────────────────────────

export const getSmsList = (pagina = 1, quantidade = 20) =>
    client.get<ApiResponse<SmsDTO[]>>(`/sindico/sms?pagina=${pagina}&quantidade=${quantidade}`)
export const createSms = (data: CadastrarSmsDTO) =>
    client.post<ApiResponse<SmsDTO>>('/sindico/sms', data)
export const updateSms = (id: number, data: ActualizarSmsDTO) =>
    client.put<ApiResponse<SmsDTO>>(`/sindico/sms/${id}`, data)
export const deleteSms = (id: number) =>
    client.delete<ApiResponse<null>>(`/sindico/sms/${id}`)

// ─── Respostas ────────────────────────────────────────────────────────────

export const getRespostas = (pagina = 1, quantidade = 20) =>
    client.get<ApiResponse<RespostaDTO[]>>(`/sindico/resposta?pagina=${pagina}&quantidade=${quantidade}`)
export const createResposta = (data: CadastrarRespostaDTO) =>
    client.post<ApiResponse<RespostaDTO>>('/sindico/resposta', data)
export const updateResposta = (id: number, data: ActualizarRespostaDTO) =>
    client.put<ApiResponse<RespostaDTO>>(`/sindico/resposta/${id}`, data)
export const deleteResposta = (id: number) =>
    client.delete<ApiResponse<null>>(`/sindico/resposta/${id}`)
