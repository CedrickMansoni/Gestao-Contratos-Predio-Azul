import { useEffect, useState, useCallback } from 'react'
import { useForm } from 'react-hook-form'
import { zodResolver } from '@hookform/resolvers/zod'
import { z } from 'zod'
import { toast } from 'react-toastify'
import { Plus, Pencil, Trash2, Search } from 'lucide-react'
import {
    getInquilinos, searchInquilinos,
    createInquilino, updateInquilino, deleteInquilino,
} from '../../api/admin'
import type { InquilinoDTO } from '../../types'
import Modal from '../../components/ui/Modal'
import ConfirmDialog from '../../components/ui/ConfirmDialog'
import Pagination from '../../components/ui/Pagination'
import EmptyState from '../../components/ui/EmptyState'
import LoadingSpinner from '../../components/ui/LoadingSpinner'

const createSchema = z.object({
    inquilinoNome: z.string().min(2, 'Nome obrigatório'),
    inquilinoTelefone: z.string().min(9, 'Telefone inválido').max(20),
})

const editSchema = createSchema.extend({
    inquilinoEstado: z.boolean(),
})

type CreateForm = z.infer<typeof createSchema>
type EditForm = z.infer<typeof editSchema>

export default function Inquilinos() {
    const [items, setItems] = useState<InquilinoDTO[]>([])
    const [loading, setLoading] = useState(true)
    const [searchQuery, setSearchQuery] = useState('')
    const [page, setPage] = useState(1)
    const [modalCreate, setModalCreate] = useState(false)
    const [editItem, setEditItem] = useState<InquilinoDTO | null>(null)
    const [deleteId, setDeleteId] = useState<number | null>(null)
    const [submitting, setSubmitting] = useState(false)
    const [deleting, setDeleting] = useState(false)

    const load = useCallback(async () => {
        setLoading(true)
        try {
            const res = searchQuery
                ? await searchInquilinos(searchQuery, page)
                : await getInquilinos(page)
            setItems(res.data.dados ?? [])
        } catch {
            toast.error('Erro ao carregar inquilinos')
        } finally {
            setLoading(false)
        }
    }, [page, searchQuery])

    useEffect(() => { load() }, [load])

    const createForm = useForm<CreateForm>({ resolver: zodResolver(createSchema) })

    const handleCreate = async (data: CreateForm) => {
        setSubmitting(true)
        try {
            const res = await createInquilino(data)
            toast.success(res.data.mensagem || 'Inquilino criado!')
            setModalCreate(false)
            createForm.reset()
            load()
        } catch (err: unknown) {
            toast.error((err as { response?: { data?: { mensagem?: string } } })?.response?.data?.mensagem ?? 'Erro ao criar')
        } finally {
            setSubmitting(false)
        }
    }

    const editForm = useForm<EditForm>({ resolver: zodResolver(editSchema) })

    const openEdit = (item: InquilinoDTO) => {
        setEditItem(item)
        editForm.reset({
            inquilinoNome: item.inquilinoNome,
            inquilinoTelefone: item.inquilinoTelefone,
            inquilinoEstado: item.inquilinoEstado,
        })
    }

    const handleEdit = async (data: EditForm) => {
        if (!editItem) return
        setSubmitting(true)
        try {
            const res = await updateInquilino(editItem.inquilinoId, data)
            toast.success(res.data.mensagem || 'Actualizado!')
            setEditItem(null)
            load()
        } catch (err: unknown) {
            toast.error((err as { response?: { data?: { mensagem?: string } } })?.response?.data?.mensagem ?? 'Erro ao actualizar')
        } finally {
            setSubmitting(false)
        }
    }

    const handleDelete = async () => {
        if (!deleteId) return
        setDeleting(true)
        try {
            const res = await deleteInquilino(deleteId)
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
            <div className="flex items-center justify-between">
                <div>
                    <h2 className="text-xl font-bold text-gray-800">Inquilinos</h2>
                    <p className="text-gray-500 text-sm mt-0.5">Gestão de inquilinos registados</p>
                </div>
                <button
                    onClick={() => { setModalCreate(true); createForm.reset() }}
                    className="flex items-center gap-2 bg-blue-600 hover:bg-blue-700 text-white px-4 py-2 rounded-lg text-sm font-medium transition-colors"
                >
                    <Plus size={16} /> Novo Inquilino
                </button>
            </div>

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

            <div className="bg-white rounded-xl border border-gray-200 overflow-hidden">
                {loading ? <LoadingSpinner /> : items.length === 0 ? <EmptyState /> : (
                    <table className="w-full text-sm">
                        <thead className="bg-gray-50 border-b border-gray-200">
                            <tr>
                                <th className="text-left px-4 py-3 text-xs font-semibold text-gray-500 uppercase tracking-wide">Nome</th>
                                <th className="text-left px-4 py-3 text-xs font-semibold text-gray-500 uppercase tracking-wide">Telefone</th>
                                <th className="text-left px-4 py-3 text-xs font-semibold text-gray-500 uppercase tracking-wide">Estado</th>
                                <th className="px-4 py-3" />
                            </tr>
                        </thead>
                        <tbody className="divide-y divide-gray-100">
                            {items.map((item) => (
                                <tr key={item.inquilinoId} className="hover:bg-gray-50">
                                    <td className="px-4 py-3 font-medium text-gray-800">{item.inquilinoNome}</td>
                                    <td className="px-4 py-3 text-gray-600">{item.inquilinoTelefone}</td>
                                    <td className="px-4 py-3">
                                        <span className={`px-2 py-0.5 rounded-full text-xs font-medium ${item.inquilinoEstado ? 'bg-green-100 text-green-700' : 'bg-red-100 text-red-700'}`}>
                                            {item.inquilinoEstado ? 'Ativo' : 'Inativo'}
                                        </span>
                                    </td>
                                    <td className="px-4 py-3">
                                        <div className="flex items-center justify-end gap-2">
                                            <button onClick={() => openEdit(item)} className="p-1.5 rounded hover:bg-blue-50 text-blue-600 transition-colors">
                                                <Pencil size={15} />
                                            </button>
                                            <button onClick={() => setDeleteId(item.inquilinoId)} className="p-1.5 rounded hover:bg-red-50 text-red-600 transition-colors">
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

            <Pagination page={page} onNext={() => setPage((p) => p + 1)} onPrev={() => setPage((p) => p - 1)} hasNext={items.length === 20} />

            {/* Create */}
            <Modal open={modalCreate} onClose={() => setModalCreate(false)} title="Novo Inquilino">
                <form onSubmit={createForm.handleSubmit(handleCreate)} className="space-y-4">
                    <Field label="Nome" error={createForm.formState.errors.inquilinoNome?.message}>
                        <input {...createForm.register('inquilinoNome')} className={cls} placeholder="Nome completo" />
                    </Field>
                    <Field label="Telefone" error={createForm.formState.errors.inquilinoTelefone?.message}>
                        <input {...createForm.register('inquilinoTelefone')} className={cls} placeholder="912345678" />
                    </Field>
                    <Btns onCancel={() => setModalCreate(false)} submitting={submitting} />
                </form>
            </Modal>

            {/* Edit */}
            <Modal open={!!editItem} onClose={() => setEditItem(null)} title="Editar Inquilino">
                <form onSubmit={editForm.handleSubmit(handleEdit)} className="space-y-4">
                    <Field label="Nome" error={editForm.formState.errors.inquilinoNome?.message}>
                        <input {...editForm.register('inquilinoNome')} className={cls} />
                    </Field>
                    <Field label="Telefone" error={editForm.formState.errors.inquilinoTelefone?.message}>
                        <input {...editForm.register('inquilinoTelefone')} className={cls} />
                    </Field>
                    <Field label="Estado">
                        <label className="flex items-center gap-2 cursor-pointer">
                            <input {...editForm.register('inquilinoEstado')} type="checkbox" className="w-4 h-4 accent-blue-600" />
                            <span className="text-sm text-gray-600">Ativo</span>
                        </label>
                    </Field>
                    <Btns onCancel={() => setEditItem(null)} submitting={submitting} />
                </form>
            </Modal>

            <ConfirmDialog
                open={!!deleteId}
                title="Remover Inquilino"
                message="Tem a certeza que pretende remover este inquilino?"
                onConfirm={handleDelete}
                onCancel={() => setDeleteId(null)}
                loading={deleting}
            />
        </div>
    )
}

function Field({ label, error, children }: { label: string; error?: string; children: React.ReactNode }) {
    return (
        <div>
            <label className="block text-sm font-medium text-gray-700 mb-1">{label}</label>
            {children}
            {error && <p className="text-red-500 text-xs mt-1">{error}</p>}
        </div>
    )
}

function Btns({ onCancel, submitting }: { onCancel: () => void; submitting: boolean }) {
    return (
        <div className="flex gap-3 pt-2">
            <button type="button" onClick={onCancel} className="flex-1 px-4 py-2 border border-gray-300 rounded-lg text-sm hover:bg-gray-50 transition-colors">Cancelar</button>
            <button type="submit" disabled={submitting} className="flex-1 px-4 py-2 bg-blue-600 text-white rounded-lg text-sm hover:bg-blue-700 disabled:opacity-60 transition-colors">
                {submitting ? 'A guardar...' : 'Guardar'}
            </button>
        </div>
    )
}

const cls = 'w-full px-3 py-2 border border-gray-300 rounded-lg text-sm focus:outline-none focus:ring-2 focus:ring-blue-500'
