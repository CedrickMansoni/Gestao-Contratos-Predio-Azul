import { useEffect, useState, useCallback } from 'react'
import { useForm } from 'react-hook-form'
import { zodResolver } from '@hookform/resolvers/zod'
import { z } from 'zod'
import { toast } from 'react-toastify'
import { Plus, Pencil, Trash2 } from 'lucide-react'
import { getPerfis, createPerfil, updatePerfil, deletePerfil } from '../../api/sindico'
import type { PerfilDTO } from '../../types'
import Modal from '../../components/ui/Modal'
import ConfirmDialog from '../../components/ui/ConfirmDialog'
import Pagination from '../../components/ui/Pagination'
import EmptyState from '../../components/ui/EmptyState'
import LoadingSpinner from '../../components/ui/LoadingSpinner'

const schema = z.object({ perfilDescricao: z.string().min(2, 'Descrição obrigatória') })
type FormData = z.infer<typeof schema>

export default function Perfis() {
    const [items, setItems] = useState<PerfilDTO[]>([])
    const [loading, setLoading] = useState(true)
    const [page, setPage] = useState(1)
    const [modalCreate, setModalCreate] = useState(false)
    const [editItem, setEditItem] = useState<PerfilDTO | null>(null)
    const [deleteId, setDeleteId] = useState<number | null>(null)
    const [submitting, setSubmitting] = useState(false)
    const [deleting, setDeleting] = useState(false)

    const load = useCallback(async () => {
        setLoading(true)
        try {
            const res = await getPerfis(page)
            setItems(res.data.dados ?? [])
        } catch { toast.error('Erro ao carregar perfis') }
        finally { setLoading(false) }
    }, [page])

    useEffect(() => { load() }, [load])

    const form = useForm<FormData>({ resolver: zodResolver(schema) })

    const handleCreate = async (data: FormData) => {
        setSubmitting(true)
        try {
            await createPerfil(data)
            toast.success('Perfil criado!')
            setModalCreate(false)
            form.reset()
            load()
        } catch { toast.error('Erro ao criar') }
        finally { setSubmitting(false) }
    }

    const editForm = useForm<FormData>({ resolver: zodResolver(schema) })
    const openEdit = (item: PerfilDTO) => { setEditItem(item); editForm.reset({ perfilDescricao: item.perfilDescricao }) }

    const handleEdit = async (data: FormData) => {
        if (!editItem) return
        setSubmitting(true)
        try {
            await updatePerfil(editItem.perfilId, data)
            toast.success('Actualizado!')
            setEditItem(null)
            load()
        } catch { toast.error('Erro ao actualizar') }
        finally { setSubmitting(false) }
    }

    const handleDelete = async () => {
        if (!deleteId) return
        setDeleting(true)
        try {
            await deletePerfil(deleteId)
            toast.success('Removido!')
            setDeleteId(null)
            load()
        } catch { toast.error('Erro ao remover') }
        finally { setDeleting(false) }
    }

    return (
        <div className="space-y-5">
            <div className="flex items-center justify-between">
                <div>
                    <h2 className="text-xl font-bold text-gray-800">Perfis</h2>
                    <p className="text-gray-500 text-sm">Perfis de utilizador do sistema</p>
                </div>
                <button onClick={() => { setModalCreate(true); form.reset() }} className={btnCls}>
                    <Plus size={16} /> Novo Perfil
                </button>
            </div>

            <div className="bg-white rounded-xl border border-gray-200 overflow-hidden">
                {loading ? <LoadingSpinner /> : items.length === 0 ? <EmptyState /> : (
                    <table className="w-full text-sm">
                        <thead className="bg-gray-50 border-b border-gray-200">
                            <tr>
                                <th className="text-left px-4 py-3 text-xs font-semibold text-gray-500 uppercase">ID</th>
                                <th className="text-left px-4 py-3 text-xs font-semibold text-gray-500 uppercase">Descrição</th>
                                <th className="px-4 py-3" />
                            </tr>
                        </thead>
                        <tbody className="divide-y divide-gray-100">
                            {items.map((item) => (
                                <tr key={item.perfilId} className="hover:bg-gray-50">
                                    <td className="px-4 py-3 text-gray-500">{item.perfilId}</td>
                                    <td className="px-4 py-3 font-medium text-gray-800">{item.perfilDescricao}</td>
                                    <td className="px-4 py-3">
                                        <div className="flex items-center justify-end gap-2">
                                            <button onClick={() => openEdit(item)} className="p-1.5 rounded hover:bg-blue-50 text-blue-600"><Pencil size={15} /></button>
                                            <button onClick={() => setDeleteId(item.perfilId)} className="p-1.5 rounded hover:bg-red-50 text-red-600"><Trash2 size={15} /></button>
                                        </div>
                                    </td>
                                </tr>
                            ))}
                        </tbody>
                    </table>
                )}
            </div>

            <Pagination page={page} onNext={() => setPage((p) => p + 1)} onPrev={() => setPage((p) => p - 1)} hasNext={items.length === 50} />

            <Modal open={modalCreate} onClose={() => setModalCreate(false)} title="Novo Perfil">
                <form onSubmit={form.handleSubmit(handleCreate)} className="space-y-4">
                    <div>
                        <label className={lbl}>Descrição</label>
                        <input {...form.register('perfilDescricao')} className={inp} placeholder="Ex: Administrador" />
                        {form.formState.errors.perfilDescricao && <p className={err}>{form.formState.errors.perfilDescricao.message}</p>}
                    </div>
                    <Btns onCancel={() => setModalCreate(false)} submitting={submitting} />
                </form>
            </Modal>

            <Modal open={!!editItem} onClose={() => setEditItem(null)} title="Editar Perfil">
                <form onSubmit={editForm.handleSubmit(handleEdit)} className="space-y-4">
                    <div>
                        <label className={lbl}>Descrição</label>
                        <input {...editForm.register('perfilDescricao')} className={inp} />
                        {editForm.formState.errors.perfilDescricao && <p className={err}>{editForm.formState.errors.perfilDescricao.message}</p>}
                    </div>
                    <Btns onCancel={() => setEditItem(null)} submitting={submitting} />
                </form>
            </Modal>

            <ConfirmDialog open={!!deleteId} title="Remover Perfil" message="Tem a certeza que pretende remover este perfil?" onConfirm={handleDelete} onCancel={() => setDeleteId(null)} loading={deleting} />
        </div>
    )
}

function Btns({ onCancel, submitting }: { onCancel: () => void; submitting: boolean }) {
    return (
        <div className="flex gap-3 pt-2">
            <button type="button" onClick={onCancel} className="flex-1 px-4 py-2 border border-gray-300 rounded-lg text-sm hover:bg-gray-50">Cancelar</button>
            <button type="submit" disabled={submitting} className="flex-1 px-4 py-2 bg-blue-600 text-white rounded-lg text-sm hover:bg-blue-700 disabled:opacity-60">{submitting ? 'A guardar...' : 'Guardar'}</button>
        </div>
    )
}

const btnCls = 'flex items-center gap-2 bg-blue-600 hover:bg-blue-700 text-white px-4 py-2 rounded-lg text-sm font-medium transition-colors'
const inp = 'w-full px-3 py-2 border border-gray-300 rounded-lg text-sm focus:outline-none focus:ring-2 focus:ring-blue-500'
const lbl = 'block text-sm font-medium text-gray-700 mb-1'
const err = 'text-red-500 text-xs mt-1'
