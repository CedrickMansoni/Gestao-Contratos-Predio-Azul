import client from './client'
import type {
    ApiResponse,
    FuncionarioDTO, CadastrarFuncionarioDTO, ActualizarFuncionarioDTO,
    InquilinoDTO, CadastrarInquilinoDTO, ActualizarInquilinoDTO,
} from '../types'

// ─── Funcionarios ─────────────────────────────────────────────────────────

export const getFuncionarios = (pagina = 1, quantidade = 20) =>
    client.get<ApiResponse<FuncionarioDTO[]>>(`/admin/funcionario?pagina=${pagina}&quantidade=${quantidade}`)

export const getFuncionario = (id: number) =>
    client.get<ApiResponse<FuncionarioDTO>>(`/admin/funcionario/${id}`)

export const searchFuncionarios = (texto: string, pagina = 1, quantidade = 20) =>
    client.get<ApiResponse<FuncionarioDTO[]>>(`/admin/funcionario/pesquisar/${encodeURIComponent(texto)}?pagina=${pagina}&quantidade=${quantidade}`)

export const createFuncionario = (data: CadastrarFuncionarioDTO) =>
    client.post<ApiResponse<FuncionarioDTO>>('/admin/funcionario', data)

export const updateFuncionario = (id: number, data: ActualizarFuncionarioDTO) =>
    client.put<ApiResponse<FuncionarioDTO>>(`/admin/funcionario/${id}`, data)

export const deleteFuncionario = (id: number) =>
    client.delete<ApiResponse<null>>(`/admin/funcionario/${id}`)

// ─── Inquilinos ───────────────────────────────────────────────────────────

export const getInquilinos = (pagina = 1, quantidade = 20) =>
    client.get<ApiResponse<InquilinoDTO[]>>(`/admin/inquilino?pagina=${pagina}&quantidade=${quantidade}`)

export const getInquilino = (id: number) =>
    client.get<ApiResponse<InquilinoDTO>>(`/admin/inquilino/${id}`)

export const searchInquilinos = (texto: string, pagina = 1, quantidade = 20) =>
    client.get<ApiResponse<InquilinoDTO[]>>(`/admin/inquilino/pesquisar/${encodeURIComponent(texto)}?pagina=${pagina}&quantidade=${quantidade}`)

export const createInquilino = (data: CadastrarInquilinoDTO) =>
    client.post<ApiResponse<InquilinoDTO>>('/admin/inquilino', data)

export const updateInquilino = (id: number, data: ActualizarInquilinoDTO) =>
    client.put<ApiResponse<InquilinoDTO>>(`/admin/inquilino/${id}`, data)

export const deleteInquilino = (id: number) =>
    client.delete<ApiResponse<null>>(`/admin/inquilino/${id}`)
