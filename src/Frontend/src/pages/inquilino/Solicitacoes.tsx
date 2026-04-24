import { useEffect, useState, useCallback } from 'react'
import { useForm } from 'react-hook-form'
import { zodResolver } from '@hookform/resolvers/zod'
import { z } from 'zod'
import { toast } from 'react-toastify'
import { Plus, Pencil, Trash2, Search } from 'lucide-react'
import {
    getSolicitacoes, searchSolicitacoes,
    createSolicitacao, updateSolicitacao, deleteSolicitacao,
} from '../../api/inquilino'
import type { SolicitacaoDTO } from '../../types'
import Modal from '../../components/ui/Modal'
import ConfirmDialog from '../../components/ui/ConfirmDialog'
import Pagination from '../../components/ui/Pagination'
import EmptyState from '../../components/ui/EmptyState'
import LoadingSpinner from '../../components/ui/LoadingSpinner'

const createSchema = z.object({
    solicitacaoNome: z.string().min(2, 'Nome obrigatório'),
    solicitacaoTelefone: z.string().min(9, 'Telefone inválido'),
})

const editSchema = createSchema.extend({
    solicitacaoEstado: z.string().min(1),
})

type CreateForm = z.infer<typeof createSchema>
type EditForm = z.infer<typeof editSchema>

const ESTADOS = ['pendente', 'aprovada', 'rejeitada', 'concluída']

export default function Solicitacoes() {
    const [items, setItems] = useState<SolicitacaoDTO[]>([])
    const [loading, setLoading] = useState(true)
    const [searchQuery, setSearchQuery] = useState('')
    const [page, setPage] = useState(1)
    const [modalCreate, setModalCreate] = useState(false)
    const [editItem, setEditItem] = useState<SolicitacaoDTO | null>(null)
    const [deleteId, setDeleteId] = useState<number | null>(null)
    const [submitting, setSubmitting] = useState(false)
    const [deleting, setDeleting] = useState(false)

    const load = useCallback(async () => {
        setLoading(true)
        try {
            const res = searchQuery
                ? await searchSolicitacoes(searchQuery)
                : await getSolicitacoes(page)
            setItems(res.data.dados ?? [])
        } catch { toast.error('Erro ao carregar solicitações') }
        finally { setLoading(false) }
    }, [page, searchQuery])

    useEffect(() => { load() }, [load])

    const createForm = useForm<CreateForm>({ resolver: zodResolver(createSchema) })
    const editForm = useForm<EditForm>({ resolver: zodResolver(editSchema) })

    const handleCreate = async (data: CreateForm) => {
        setSubmitting(true)
        try {
            await createSolicitacao(data)
            toast.success('Solicitação criada!')
            setModalCreate(false)
            createForm.reset()
            load()
        } catch (err: unknown) {
            toast.error((err as { response?: { data?: { mensagem?: string } } })?.response?.data?.mensagem ?? 'Erro ao criar')
        } finally { setSubmitting(false) }
    }

    const openEdit = (item: SolicitacaoDTO) => {
        setEditItem(item)
        editForm.reset({
            solicitacaoNome: item.solicitacaoNome,
            solicitacaoTelefone: item.solicitacaoTelefone,
            solicitacaoEstado: item.solicitacaoEstado,
        })
    }

    const handleEdit = async (data: EditForm) => {
        if (!editItem) return
        setSubmitting(true)
        try {
            await updateSolicitacao(editItem.solicitacaoId, data)
            toast.success('Actualizado!')
            setEditItem(null)
            load()
        } catch { toast.error('Erro ao actualizar') }
        finally { setSubmitting(false) }
    }

    const handleDelete = async () => {
        if (!deleteId) return
        setDeleting(true)
        try { await deleteSolicitacao(deleteId); toast.success('Removido!'); setDeleteId(null); load() }
        catch { toast.error('Erro ao remover') }
        finally { setDeleting(false) }
    }

    const estadoCls = (e: string) => {
        switch (e) {
            case 'pendente': return 'bg-yellow-100 text-yellow-700'
            case 'aprovada': return 'bg-green-100 text-green-700'
            case 'rejeitada': return 'bg-red-100 text-red-700'
            default: return 'bg-gray-100 text-gray-700'
        }
    }

    return (
        <div className="space-y-5">
            <div className="flex items-center justify-between">
                <div>
                    <h2 className="text-xl font-bold text-gray-800">Solicitações</h2>
                    <p className="text-gray-500 text-sm">As suas solicitações de visita e notificação</p>
                </div>
                <button onClick={() => { setModalCreate(true); createForm.reset() }} className={btnCls}>
                    <Plus size={16} /> Nova Solicitação
                </button>
            </div>

            <div className="relative max-w-xs">
                <Search size={16} className="absolute left-3 top-1/2 -translate-y-1/2 text-gray-400" />
                <input type="text" placeholder="Pesquisar..." value={searchQuery}
                    onChange={(e) => { setSearchQuery(e.target.value); setPage(1) }}
                    className="w-full pl-9 pr-4 py-2 border border-gray-300 rounded-lg text-sm focus:outline-none focus:ring-2 focus:ring-blue-500" />
            </div>

            <div className="bg-white rounded-xl border border-gray-200 overflow-hidden">
                {loading ? <LoadingSpinner /> : items.length === 0 ? <EmptyState message="Nenhuma solicitação registada." /> : (
                    <table className="w-full text-sm">
                        <thead className="bg-gray-50 border-b border-gray-200">
                            <tr>
                                <th className="text-left px-4 py-3 text-xs font-semibold text-gray-500 uppercase">Nome</th>
                                <th className="text-left px-4 py-3 text-xs font-semibold text-gray-500 uppercase">Telefone</th>
                                <th className="text-left px-4 py-3 text-xs font-semibold text-gray-500 uppercase">Data</th>
                                <th className="text-left px-4 py-3 text-xs font-semibold text-gray-500 uppercase">Estado</th>
                                <th className="px-4 py-3" />
                            </tr>
                        </thead>
                        <tbody className="divide-y divide-gray-100">
                            {items.map((item) => (
                                <tr key={item.solicitacaoId} className="hover:bg-gray-50">
                                    <td className="px-4 py-3 font-medium text-gray-800">{item.solicitacaoNome}</td>
                                    <td className="px-4 py-3 text-gray-600">{item.solicitacaoTelefone}</td>
                                    <td className="px-4 py-3 text-gray-500 text-xs">{new Date(item.solicitacaoData).toLocaleDateString('pt-AO')}</td>
                                    <td className="px-4 py-3">
                                        <span className={`px-2 py-0.5 rounded-full text-xs font-medium ${estadoCls(item.solicitacaoEstado)}`}>
                                            {item.solicitacaoEstado}
                                        </span>
                                    </td>
                                    <td className="px-4 py-3">
                                        <div className="flex items-center justify-end gap-2">
                                            <button onClick={() => openEdit(item)} className="p-1.5 rounded hover:bg-blue-50 text-blue-600"><Pencil size={15} /></button>
                                            <button onClick={() => setDeleteId(item.solicitacaoId)} className="p-1.5 rounded hover:bg-red-50 text-red-600"><Trash2 size={15} /></button>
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
            <Modal open={modalCreate} onClose={() => setModalCreate(false)} title="Nova Solicitação">
                <form onSubmit={createForm.handleSubmit(handleCreate)} className="space-y-4">
                    <div>
                        <label className={lbl}>Nome</label>
                        <input {...createForm.register('solicitacaoNome')} className={inp} placeholder="Seu nome" />
                        {createForm.formState.errors.solicitacaoNome && <p className={errCls}>{createForm.formState.errors.solicitacaoNome.message}</p>}
                    </div>
                    <div>
                        <label className={lbl}>Telefone</label>
                        <input {...createForm.register('solicitacaoTelefone')} className={inp} placeholder="912345678" />
                        {createForm.formState.errors.solicitacaoTelefone && <p className={errCls}>{createForm.formState.errors.solicitacaoTelefone.message}</p>}
                    </div>
                    <div className="flex gap-3 pt-2">
                        <button type="button" onClick={() => setModalCreate(false)} className={cancelBtn}>Cancelar</button>
                        <button type="submit" disabled={submitting} className={saveBtn}>{submitting ? 'A enviar...' : 'Enviar'}</button>
                    </div>
                </form>
            </Modal>

            {/* Edit */}
            <Modal open={!!editItem} onClose={() => setEditItem(null)} title="Editar Solicitação">
                <form onSubmit={editForm.handleSubmit(handleEdit)} className="space-y-4">
                    <div>
                        <label className={lbl}>Nome</label>
                        <input {...editForm.register('solicitacaoNome')} className={inp} />
                        {editForm.formState.errors.solicitacaoNome && <p className={errCls}>{editForm.formState.errors.solicitacaoNome.message}</p>}
                    </div>
                    <div>
                        <label className={lbl}>Telefone</label>
                        <input {...editForm.register('solicitacaoTelefone')} className={inp} />
                    </div>
                    <div>
                        <label className={lbl}>Estado</label>
                        <select {...editForm.register('solicitacaoEstado')} className={inp}>
                            {ESTADOS.map((e) => <option key={e} value={e}>{e}</option>)}
                        </select>
                    </div>
                    <div className="flex gap-3 pt-2">
                        <button type="button" onClick={() => setEditItem(null)} className={cancelBtn}>Cancelar</button>
                        <button type="submit" disabled={submitting} className={saveBtn}>{submitting ? 'A guardar...' : 'Guardar'}</button>
                    </div>
                </form>
            </Modal>

            <ConfirmDialog open={!!deleteId} title="Remover Solicitação" message="Tem a certeza que pretende remover esta solicitação?" onConfirm={handleDelete} onCancel={() => setDeleteId(null)} loading={deleting} />
        </div>
    )
}

const btnCls = 'flex items-center gap-2 bg-blue-600 hover:bg-blue-700 text-white px-4 py-2 rounded-lg text-sm font-medium transition-colors'
const inp = 'w-full px-3 py-2 border border-gray-300 rounded-lg text-sm focus:outline-none focus:ring-2 focus:ring-blue-500'
const lbl = 'block text-sm font-medium text-gray-700 mb-1'
const errCls = 'text-red-500 text-xs mt-1'
const cancelBtn = 'flex-1 px-4 py-2 border border-gray-300 rounded-lg text-sm hover:bg-gray-50'
const saveBtn = 'flex-1 px-4 py-2 bg-blue-600 text-white rounded-lg text-sm hover:bg-blue-700 disabled:opacity-60'
