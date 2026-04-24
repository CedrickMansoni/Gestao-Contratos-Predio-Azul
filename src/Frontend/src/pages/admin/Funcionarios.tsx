import { useEffect, useState, useCallback } from 'react'
import { useForm } from 'react-hook-form'
import { zodResolver } from '@hookform/resolvers/zod'
import { z } from 'zod'
import { toast } from 'react-toastify'
import { Plus, Pencil, Trash2, Search } from 'lucide-react'
import {
    getFuncionarios, searchFuncionarios,
    createFuncionario, updateFuncionario, deleteFuncionario,
} from '../../api/admin'
import type { FuncionarioDTO } from '../../types'
import Modal from '../../components/ui/Modal'
import ConfirmDialog from '../../components/ui/ConfirmDialog'
import Pagination from '../../components/ui/Pagination'
import EmptyState from '../../components/ui/EmptyState'
import LoadingSpinner from '../../components/ui/LoadingSpinner'

// ─── Schemas ──────────────────────────────────────────────────────────────

const createSchema = z.object({
    funcionarioNome: z.string().min(2, 'Nome obrigatório'),
    funcionarioTelefone: z.string().min(9, 'Telefone inválido').max(9),
    funcionarioIdPerfil: z.coerce.number().min(1, 'Perfil obrigatório'),
})

const editSchema = createSchema.extend({
    funcionarioEstado: z.boolean(),
})

type CreateForm = z.infer<typeof createSchema>
type EditForm = z.infer<typeof editSchema>

// ─── Component ────────────────────────────────────────────────────────────

export default function Funcionarios() {
    const [items, setItems] = useState<FuncionarioDTO[]>([])
    const [loading, setLoading] = useState(true)
    const [searchQuery, setSearchQuery] = useState('')
    const [page, setPage] = useState(1)

    const [modalCreate, setModalCreate] = useState(false)
    const [editItem, setEditItem] = useState<FuncionarioDTO | null>(null)
    const [deleteId, setDeleteId] = useState<number | null>(null)
    const [submitting, setSubmitting] = useState(false)
    const [deleting, setDeleting] = useState(false)

    // Load
    const load = useCallback(async () => {
        setLoading(true)
        try {
            const res = searchQuery
                ? await searchFuncionarios(searchQuery, page)
                : await getFuncionarios(page)
            setItems(res.data.dados ?? [])
        } catch {
            toast.error('Erro ao carregar funcionários')
        } finally {
            setLoading(false)
        }
    }, [page, searchQuery])

    useEffect(() => { load() }, [load])

    // Create form
    const createForm = useForm<CreateForm>({ resolver: zodResolver(createSchema) })

    const handleCreate = async (data: CreateForm) => {
        setSubmitting(true)
        try {
            const res = await createFuncionario(data)
            toast.success(res.data.mensagem || 'Funcionário criado!')
            setModalCreate(false)
            createForm.reset()
            load()
        } catch (err: unknown) {
            toast.error((err as { response?: { data?: { mensagem?: string } } })?.response?.data?.mensagem ?? 'Erro ao criar')
        } finally {
            setSubmitting(false)
        }
    }

    // Edit form
    const editForm = useForm<EditForm>({ resolver: zodResolver(editSchema) })

    const openEdit = (item: FuncionarioDTO) => {
        setEditItem(item)
        editForm.reset({
            funcionarioNome: item.funcionarioNome,
            funcionarioTelefone: item.funcionarioTelefone,
            funcionarioEstado: item.funcionarioEstado,
            funcionarioIdPerfil: item.funcionarioIdPerfil,
        })
    }

    const handleEdit = async (data: EditForm) => {
        if (!editItem) return
        setSubmitting(true)
        try {
            const res = await updateFuncionario(editItem.funcionarioId, data)
            toast.success(res.data.mensagem || 'Actualizado!')
            setEditItem(null)
            load()
        } catch (err: unknown) {
            toast.error((err as { response?: { data?: { mensagem?: string } } })?.response?.data?.mensagem ?? 'Erro ao actualizar')
        } finally {
            setSubmitting(false)
        }
    }

    // Delete
    const handleDelete = async () => {
        if (!deleteId) return
        setDeleting(true)
        try {
            const res = await deleteFuncionario(deleteId)
            toast.success(res.data.mensagem || 'Removido!')
            setDeleteId(null)
            load()
        } catch (err: unknown) {
            toast.error((err as { response?: { data?: { mensagem?: string } } })?.response?.data?.mensagem ?? 'Erro ao remover')
        } finally {
            setDeleting(false)
        }
    }

    return (
        <div className="space-y-5">
            {/* Header */}
            <div className="flex items-center justify-between">
                <div>
                    <h2 className="text-xl font-bold text-gray-800">Funcionários</h2>
                    <p className="text-gray-500 text-sm mt-0.5">Gestão de funcionários do sistema</p>
                </div>
                <button
                    onClick={() => { setModalCreate(true); createForm.reset() }}
                    className="flex items-center gap-2 bg-blue-600 hover:bg-blue-700 text-white px-4 py-2 rounded-lg text-sm font-medium transition-colors"
                >
                    <Plus size={16} /> Novo Funcionário
                </button>
            </div>

            {/* Search */}
            <div className="relative max-w-xs">
                <Search size={16} className="absolute left-3 top-1/2 -translate-y-1/2 text-gray-400" />
                <input
                    type="text"
                    placeholder="Pesquisar..."
                    value={searchQuery}
                    onChange={(e) => { setSearchQuery(e.target.value); setPage(1) }}
                    className="w-full pl-9 pr-4 py-2 border border-gray-300 rounded-lg text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
                />
            </div>

            {/* Table */}
            <div className="bg-white rounded-xl border border-gray-200 overflow-hidden">
                {loading ? (
                    <LoadingSpinner />
                ) : items.length === 0 ? (
                    <EmptyState />
                ) : (
                    <table className="w-full text-sm">
                        <thead className="bg-gray-50 border-b border-gray-200">
                            <tr>
                                <th className="text-left px-4 py-3 text-xs font-semibold text-gray-500 uppercase tracking-wide">Nome</th>
                                <th className="text-left px-4 py-3 text-xs font-semibold text-gray-500 uppercase tracking-wide">Telefone</th>
                                <th className="text-left px-4 py-3 text-xs font-semibold text-gray-500 uppercase tracking-wide">Perfil</th>
                                <th className="text-left px-4 py-3 text-xs font-semibold text-gray-500 uppercase tracking-wide">Estado</th>
                                <th className="px-4 py-3" />
                            </tr>
                        </thead>
                        <tbody className="divide-y divide-gray-100">
                            {items.map((item) => (
                                <tr key={item.funcionarioId} className="hover:bg-gray-50">
                                    <td className="px-4 py-3 font-medium text-gray-800">{item.funcionarioNome}</td>
                                    <td className="px-4 py-3 text-gray-600">{item.funcionarioTelefone}</td>
                                    <td className="px-4 py-3 text-gray-600">{item.funcionarioPerfil}</td>
                                    <td className="px-4 py-3">
                                        <span className={`px-2 py-0.5 rounded-full text-xs font-medium ${item.funcionarioEstado ? 'bg-green-100 text-green-700' : 'bg-red-100 text-red-700'}`}>
                                            {item.funcionarioEstado ? 'Ativo' : 'Inativo'}
                                        </span>
                                    </td>
                                    <td className="px-4 py-3">
                                        <div className="flex items-center justify-end gap-2">
                                            <button onClick={() => openEdit(item)} className="p-1.5 rounded hover:bg-blue-50 text-blue-600 transition-colors">
                                                <Pencil size={15} />
                                            </button>
                                            <button onClick={() => setDeleteId(item.funcionarioId)} className="p-1.5 rounded hover:bg-red-50 text-red-600 transition-colors">
                                                <Trash2 size={15} />
                                            </button>
                                        </div>
                                    </td>
                                </tr>
                            ))}
                        </tbody>
                    </table>
                )}
            </div>

            <Pagination
                page={page}
                onNext={() => setPage((p) => p + 1)}
                onPrev={() => setPage((p) => p - 1)}
                hasNext={items.length === 20}
            />

            {/* Create Modal */}
            <Modal open={modalCreate} onClose={() => setModalCreate(false)} title="Novo Funcionário">
                <form onSubmit={createForm.handleSubmit(handleCreate)} className="space-y-4">
                    <FormField label="Nome" error={createForm.formState.errors.funcionarioNome?.message}>
                        <input {...createForm.register('funcionarioNome')} className={inputCls} placeholder="Nome completo" />
                    </FormField>
                    <FormField label="Telefone" error={createForm.formState.errors.funcionarioTelefone?.message}>
                        <input {...createForm.register('funcionarioTelefone')} className={inputCls} placeholder="912345678" maxLength={9} />
                    </FormField>
                    <FormField label="ID do Perfil" error={createForm.formState.errors.funcionarioIdPerfil?.message}>
                        <input {...createForm.register('funcionarioIdPerfil')} type="number" className={inputCls} placeholder="Ex: 1" />
                    </FormField>
                    <div className="flex gap-3 pt-2">
                        <button type="button" onClick={() => setModalCreate(false)} className={cancelBtn}>Cancelar</button>
                        <button type="submit" disabled={submitting} className={submitBtn}>
                            {submitting ? 'A guardar...' : 'Guardar'}
                        </button>
                    </div>
                </form>
            </Modal>

            {/* Edit Modal */}
            <Modal open={!!editItem} onClose={() => setEditItem(null)} title="Editar Funcionário">
                <form onSubmit={editForm.handleSubmit(handleEdit)} className="space-y-4">
                    <FormField label="Nome" error={editForm.formState.errors.funcionarioNome?.message}>
                        <input {...editForm.register('funcionarioNome')} className={inputCls} />
                    </FormField>
                    <FormField label="Telefone" error={editForm.formState.errors.funcionarioTelefone?.message}>
                        <input {...editForm.register('funcionarioTelefone')} className={inputCls} maxLength={9} />
                    </FormField>
                    <FormField label="ID do Perfil" error={editForm.formState.errors.funcionarioIdPerfil?.message}>
                        <input {...editForm.register('funcionarioIdPerfil')} type="number" className={inputCls} />
                    </FormField>
                    <FormField label="Estado">
                        <label className="flex items-center gap-2 cursor-pointer">
                            <input {...editForm.register('funcionarioEstado')} type="checkbox" className="w-4 h-4 rounded accent-blue-600" />
                            <span className="text-sm text-gray-600">Ativo</span>
                        </label>
                    </FormField>
                    <div className="flex gap-3 pt-2">
                        <button type="button" onClick={() => setEditItem(null)} className={cancelBtn}>Cancelar</button>
                        <button type="submit" disabled={submitting} className={submitBtn}>
                            {submitting ? 'A guardar...' : 'Guardar'}
                        </button>
                    </div>
                </form>
            </Modal>

            {/* Delete */}
            <ConfirmDialog
                open={!!deleteId}
                title="Remover Funcionário"
                message="Tem a certeza que pretende remover este funcionário? Esta acção não pode ser revertida."
                onConfirm={handleDelete}
                onCancel={() => setDeleteId(null)}
                loading={deleting}
            />
        </div>
    )
}

// ─── Helpers ──────────────────────────────────────────────────────────────

function FormField({ label, error, children }: { label: string; error?: string; children: React.ReactNode }) {
    return (
        <div>
            <label className="block text-sm font-medium text-gray-700 mb-1">{label}</label>
            {children}
            {error && <p className="text-red-500 text-xs mt-1">{error}</p>}
        </div>
    )
}

const inputCls = 'w-full px-3 py-2 border border-gray-300 rounded-lg text-sm focus:outline-none focus:ring-2 focus:ring-blue-500'
const cancelBtn = 'flex-1 px-4 py-2 border border-gray-300 rounded-lg text-sm hover:bg-gray-50 transition-colors'
const submitBtn = 'flex-1 px-4 py-2 bg-blue-600 text-white rounded-lg text-sm hover:bg-blue-700 disabled:opacity-60 transition-colors'
