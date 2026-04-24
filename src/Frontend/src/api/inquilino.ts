import client from './client'
import type {
    ApiResponse,
    SolicitacaoDTO, CadastrarSolicitacaoDTO, ActualizarSolicitacaoDTO,
} from '../types'

export const getSolicitacoes = (pagina = 1, quantidade = 20) =>
    client.get<ApiResponse<SolicitacaoDTO[]>>(`/inquilino/solicitacao?pagina=${pagina}&quantidade=${quantidade}`)

export const getSolicitacao = (id: number) =>
    client.get<ApiResponse<SolicitacaoDTO>>(`/inquilino/solicitacao/${id}`)

export const searchSolicitacoes = (texto: string) =>
    client.get<ApiResponse<SolicitacaoDTO[]>>(`/inquilino/solicitacao/pesquisar/${encodeURIComponent(texto)}`)

export const createSolicitacao = (data: CadastrarSolicitacaoDTO) =>
    client.post<ApiResponse<SolicitacaoDTO>>('/inquilino/solicitacao', data)

export const updateSolicitacao = (id: number, data: ActualizarSolicitacaoDTO) =>
    client.put<ApiResponse<SolicitacaoDTO>>(`/inquilino/solicitacao/${id}`, data)

export const deleteSolicitacao = (id: number) =>
    client.delete<ApiResponse<null>>(`/inquilino/solicitacao/${id}`)
